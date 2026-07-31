using CinemaBooking.Application.DTOs;
using CinemaBooking.Application.Interfaces;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Domain.Enums;
using CinemaBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.Services;

public class ScreeningService : IScreeningService
{
    private readonly AppDbContext _db;

    public ScreeningService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ScreeningDto>> GetByFilmIdAsync(int filmId)
    {
        return await _db.Screenings
            .Where(s => s.FilmId == filmId
                        && s.Status == ScreeningStatus.Scheduled
                        && s.StartDateTime >= DateTime.UtcNow)
            .OrderBy(s => s.StartDateTime)
            .Select(s => new ScreeningDto
            {
                Id = s.Id,
                StartDateTime = s.StartDateTime,
                Language = s.Language,
                Subtitles = s.Subtitles,
                BasePrice = s.BasePrice,
                Status = s.Status.ToString(),
                SalonId = s.SalonId,
                SalonName = s.Salon.Name,
                ScreenType = s.Salon.ScreenType.ToString()
            })
            .ToListAsync();
    }

    public async Task<SeatMapDto?> GetSeatMapAsync(int screeningId)
    {
        var screening = await _db.Screenings
            .Include(s => s.Salon)
            .FirstOrDefaultAsync(s => s.Id == screeningId);

        if (screening == null)
            return null;

        var takenSeatIds = await _db.BookingSeats
            .Where(bs => bs.ScreeningId == screeningId && bs.Status != BookingSeatStatus.Cancelled)
            .Select(bs => bs.SeatId)
            .ToListAsync();

        var seats = await _db.Seats
            .Where(seat => seat.SalonId == screening.SalonId)
            .OrderBy(seat => seat.RowLabel)
            .ThenBy(seat => seat.SeatNumber)
            .Select(seat => new SeatDto
            {
                Id = seat.Id,
                RowLabel = seat.RowLabel,
                SeatNumber = seat.SeatNumber,
                SeatType = seat.SeatType.ToString(),
                IsTaken = takenSeatIds.Contains(seat.Id)
            })
            .ToListAsync();

        return new SeatMapDto
        {
            ScreeningId = screening.Id,
            SalonId = screening.SalonId,
            SalonName = screening.Salon.Name,
            Seats = seats
        };
    }

    public async Task<List<ScreeningDto>> GetAllAsync()
    {
        return await _db.Screenings
            .OrderByDescending(s => s.StartDateTime)
            .Select(s => new ScreeningDto
            {
                Id = s.Id,
                StartDateTime = s.StartDateTime,
                Language = s.Language,
                Subtitles = s.Subtitles,
                BasePrice = s.BasePrice,
                Status = s.Status.ToString(),
                SalonId = s.SalonId,
                SalonName = s.Salon.Name,
                ScreenType = s.Salon.ScreenType.ToString()
            })
            .ToListAsync();
    }

    public async Task<ScreeningDto?> UpdateAsync(int id, UpdateScreeningDto dto)
    {
        var screening = await _db.Screenings
            .Include(s => s.Salon)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (screening == null)
            return null;

        if (!Enum.TryParse<ScreeningStatus>(dto.Status, out var status))
            throw new Application.Exceptions.InvalidBookingStateException(
                $"'{dto.Status}' is not a valid screening status.");

        screening.StartDateTime = dto.StartDateTime;
        screening.Language = dto.Language;
        screening.Subtitles = dto.Subtitles;
        screening.BasePrice = dto.BasePrice;
        screening.Status = status;

        await _db.SaveChangesAsync();

        return new ScreeningDto
        {
            Id = screening.Id,
            StartDateTime = screening.StartDateTime,
            Language = screening.Language,
            Subtitles = screening.Subtitles,
            BasePrice = screening.BasePrice,
            Status = screening.Status.ToString(),
            SalonId = screening.SalonId,
            SalonName = screening.Salon.Name,
            ScreenType = screening.Salon.ScreenType.ToString()
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        // Same reasoning as Film deletion: screenings with existing bookings
        // can't be hard-deleted (BookingSeat -> Screening is ON DELETE
        // RESTRICT so ticket history survives). Cancel it instead so it
        // disappears from "upcoming showtimes" without breaking history.
        var screening = await _db.Screenings.FirstOrDefaultAsync(s => s.Id == id);
        if (screening == null)
            return false;

        var hasBookings = await _db.BookingSeats.AnyAsync(bs => bs.ScreeningId == id);
        if (hasBookings)
        {
            screening.Status = ScreeningStatus.Cancelled;
            await _db.SaveChangesAsync();
            return true;
        }

        _db.Screenings.Remove(screening);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<ScreeningDto> CreateAsync(CreateScreeningDto dto)
    {
        var screening = new Screening
        {
            FilmId = dto.FilmId,
            SalonId = dto.SalonId,
            StartDateTime = dto.StartDateTime,
            Language = dto.Language,
            Subtitles = dto.Subtitles,
            BasePrice = dto.BasePrice,
            Status = ScreeningStatus.Scheduled,
            CreatedAt = DateTime.UtcNow
        };

        _db.Screenings.Add(screening);
        await _db.SaveChangesAsync();

        var salon = await _db.Salons.FirstAsync(s => s.Id == dto.SalonId);

        return new ScreeningDto
        {
            Id = screening.Id,
            StartDateTime = screening.StartDateTime,
            Language = screening.Language,
            Subtitles = screening.Subtitles,
            BasePrice = screening.BasePrice,
            Status = screening.Status.ToString(),
            SalonId = salon.Id,
            SalonName = salon.Name,
            ScreenType = salon.ScreenType.ToString()
        };
    }

    public async Task<ScreeningOccupancyDto?> GetOccupancyAsync(int screeningId)
    {
        var screening = await _db.Screenings
            .Include(s => s.Film)
            .Include(s => s.Salon)
            .FirstOrDefaultAsync(s => s.Id == screeningId);

        if (screening == null)
            return null;

        var bookedCount = await _db.BookingSeats
            .CountAsync(bs => bs.ScreeningId == screeningId && bs.Status == BookingSeatStatus.Booked);

        var revenue = await _db.BookingSeats
            .Where(bs => bs.ScreeningId == screeningId && bs.Status == BookingSeatStatus.Booked)
            .SumAsync(bs => (decimal?)bs.Price) ?? 0;

        return new ScreeningOccupancyDto
        {
            ScreeningId = screening.Id,
            FilmTitle = screening.Film.Title,
            StartDateTime = screening.StartDateTime,
            TotalSeats = screening.Salon.Capacity,
            BookedSeats = bookedCount,
            Revenue = revenue
        };
    }
}
