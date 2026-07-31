using CinemaBooking.Application.DTOs;
using CinemaBooking.Application.Exceptions;
using CinemaBooking.Application.Interfaces;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Domain.Enums;
using CinemaBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.Services;

public class BookingService : IBookingService
{
    private readonly AppDbContext _db;
    private const int HoldMinutes = 5;

    public BookingService(AppDbContext db)
    {
        _db = db;
    }

    // Creates a Pending booking and Held seat rows inside a transaction.
    // The database's unique constraint on (screening_id, active_seat_lock)
    // is the actual source of truth for concurrency safety: if another
    // request already holds one of these seats, SaveChangesAsync throws
    // a DbUpdateException, which we translate into a 409-friendly
    // SeatUnavailableException rather than letting a generic 500 escape.
    public async Task<BookingDto> CreateBookingAsync(int userId, CreateBookingDto dto)
    {
        if (dto.SeatIds.Count == 0)
            throw new InvalidBookingStateException("At least one seat must be selected.");

        var screening = await _db.Screenings
            .Include(s => s.Film)
            .Include(s => s.Salon)
            .FirstOrDefaultAsync(s => s.Id == dto.ScreeningId);

        if (screening == null)
            throw new NotFoundException($"Screening {dto.ScreeningId} was not found.");

        if (screening.Status != ScreeningStatus.Scheduled || screening.StartDateTime <= DateTime.UtcNow)
            throw new InvalidBookingStateException("This screening is no longer available for booking.");

        // Fail fast on obviously-taken seats before hitting the DB constraint,
        // for a friendlier error message (the constraint is still the real guard).
        var alreadyTaken = await _db.BookingSeats
            .Where(bs => bs.ScreeningId == dto.ScreeningId
                         && bs.Status != BookingSeatStatus.Cancelled
                         && dto.SeatIds.Contains(bs.SeatId))
            .Select(bs => bs.SeatId)
            .ToListAsync();

        if (alreadyTaken.Count > 0)
            throw new SeatUnavailableException(alreadyTaken);

        var seats = await _db.Seats
            .Where(s => s.SalonId == screening.SalonId && dto.SeatIds.Contains(s.Id))
            .ToListAsync();

        if (seats.Count != dto.SeatIds.Count)
            throw new InvalidBookingStateException("One or more selected seats do not belong to this screening's salon.");

        await using var transaction = await _db.Database.BeginTransactionAsync();

        var booking = new Booking
        {
            UserId = userId,
            ScreeningId = dto.ScreeningId,
            Status = BookingStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddMinutes(HoldMinutes),
            TotalPrice = seats.Count * screening.BasePrice
        };

        foreach (var seat in seats)
        {
            booking.BookingSeats.Add(new BookingSeat
            {
                ScreeningId = dto.ScreeningId,
                SeatId = seat.Id,
                Price = screening.BasePrice,
                Status = BookingSeatStatus.Held
            });
        }

        _db.Bookings.Add(booking);

        try
        {
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (DbUpdateException)
        {
            // The unique index caught a race: someone else grabbed one of
            // these seats between our pre-check and this insert.
            await transaction.RollbackAsync();
            throw new SeatUnavailableException(dto.SeatIds);
        }

        return await MapToBookingDtoAsync(booking.Id);
    }

    public async Task<BookingDto> ConfirmBookingAsync(int userId, int bookingId, PaymentConfirmationDto payment)
    {
        var booking = await _db.Bookings
            .Include(b => b.BookingSeats)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null)
            throw new BookingNotFoundException(bookingId);

        if (booking.UserId != userId)
            throw new UnauthorizedAccessAppException("This booking does not belong to you.");

        if (booking.Status == BookingStatus.Expired || (booking.ExpiresAt.HasValue && booking.ExpiresAt < DateTime.UtcNow))
            throw new BookingExpiredException(bookingId);

        if (booking.Status != BookingStatus.Pending)
            throw new InvalidBookingStateException($"Booking {bookingId} is already {booking.Status} and cannot be confirmed.");

        booking.Status = BookingStatus.Confirmed;
        foreach (var seat in booking.BookingSeats)
            seat.Status = BookingSeatStatus.Booked;

        _db.Payments.Add(new Payment
        {
            BookingId = booking.Id,
            Amount = booking.TotalPrice,
            Provider = payment.Provider,
            ProviderTransactionId = payment.ProviderTransactionId,
            Status = PaymentStatus.Succeeded,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();

        return await MapToBookingDtoAsync(booking.Id);
    }

    public async Task CancelBookingAsync(int userId, int bookingId)
    {
        var booking = await _db.Bookings
            .Include(b => b.BookingSeats)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null)
            throw new BookingNotFoundException(bookingId);

        if (booking.UserId != userId)
            throw new UnauthorizedAccessAppException("This booking does not belong to you.");

        if (booking.Status is BookingStatus.Cancelled or BookingStatus.Expired)
            return; // already in a terminal state, nothing to do

        booking.Status = BookingStatus.Cancelled;
        foreach (var seat in booking.BookingSeats)
            seat.Status = BookingSeatStatus.Cancelled;

        await _db.SaveChangesAsync();
    }

    public async Task<List<BookingDto>> GetMyBookingsAsync(int userId)
    {
        var bookingIds = await _db.Bookings
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => b.Id)
            .ToListAsync();

        var results = new List<BookingDto>();
        foreach (var id in bookingIds)
            results.Add(await MapToBookingDtoAsync(id));

        return results;
    }

    // Called by the background expiry job. Returns count of bookings expired.
    public async Task<int> ExpirePendingBookingsAsync()
    {
        var expired = await _db.Bookings
            .Include(b => b.BookingSeats)
            .Where(b => b.Status == BookingStatus.Pending && b.ExpiresAt < DateTime.UtcNow)
            .ToListAsync();

        foreach (var booking in expired)
        {
            booking.Status = BookingStatus.Expired;
            foreach (var seat in booking.BookingSeats)
                seat.Status = BookingSeatStatus.Cancelled;
        }

        if (expired.Count > 0)
            await _db.SaveChangesAsync();

        return expired.Count;
    }

    private async Task<BookingDto> MapToBookingDtoAsync(int bookingId)
    {
        var booking = await _db.Bookings
            .Include(b => b.Screening).ThenInclude(s => s.Film)
            .Include(b => b.BookingSeats).ThenInclude(bs => bs.Seat)
            .FirstAsync(b => b.Id == bookingId);

        return new BookingDto
        {
            Id = booking.Id,
            ScreeningId = booking.ScreeningId,
            FilmTitle = booking.Screening.Film.Title,
            ScreeningStart = booking.Screening.StartDateTime,
            Status = booking.Status.ToString(),
            TotalPrice = booking.TotalPrice,
            CreatedAt = booking.CreatedAt,
            ExpiresAt = booking.ExpiresAt,
            Seats = booking.BookingSeats
                .Where(bs => bs.Status != BookingSeatStatus.Cancelled)
                .Select(bs => new BookingSeatDto
                {
                    SeatId = bs.SeatId,
                    RowLabel = bs.Seat.RowLabel,
                    SeatNumber = bs.Seat.SeatNumber,
                    Price = bs.Price
                })
                .ToList()
        };
    }
}
