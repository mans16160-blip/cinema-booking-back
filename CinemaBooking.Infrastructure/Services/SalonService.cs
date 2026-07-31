using CinemaBooking.Application.DTOs;
using CinemaBooking.Application.Exceptions;
using CinemaBooking.Application.Interfaces;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Domain.Enums;
using CinemaBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.Services;

public class SalonService : ISalonService
{
    private readonly AppDbContext _db;

    public SalonService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<SalonDto>> GetAllAsync()
    {
        return await _db.Salons
            .Select(s => new SalonDto
            {
                Id = s.Id,
                Name = s.Name,
                Capacity = s.Capacity,
                ScreenType = s.ScreenType.ToString(),
                SeatCount = s.Seats.Count
            })
            .ToListAsync();
    }

    public async Task<SalonDto?> GetByIdAsync(int id)
    {
        return await _db.Salons
            .Where(s => s.Id == id)
            .Select(s => new SalonDto
            {
                Id = s.Id,
                Name = s.Name,
                Capacity = s.Capacity,
                ScreenType = s.ScreenType.ToString(),
                SeatCount = s.Seats.Count
            })
            .FirstOrDefaultAsync();
    }

    public async Task<SalonDto> CreateAsync(CreateSalonDto dto)
    {
        if (!Enum.TryParse<ScreenType>(dto.ScreenType, out var screenType))
            throw new InvalidBookingStateException($"'{dto.ScreenType}' is not a valid screen type.");

        if (dto.Rows < 1 || dto.SeatsPerRow < 1)
            throw new InvalidBookingStateException("Rows and seats per row must both be at least 1.");

        var salon = new Salon
        {
            Name = dto.Name,
            ScreenType = screenType,
            Capacity = dto.Rows * dto.SeatsPerRow
        };

        // Mirrors the layout pattern from the original seed script: front two
        // rows are VIP, the back row has wheelchair-accessible seats, and
        // everything else is Standard.
        for (var r = 0; r < dto.Rows; r++)
        {
            var rowLabel = ((char)('A' + r)).ToString();
            var seatType = r == dto.Rows - 1
                ? SeatType.Wheelchair
                : r < 2 ? SeatType.VIP : SeatType.Standard;

            for (var n = 1; n <= dto.SeatsPerRow; n++)
            {
                salon.Seats.Add(new Seat
                {
                    RowLabel = rowLabel,
                    SeatNumber = n,
                    SeatType = seatType
                });
            }
        }

        _db.Salons.Add(salon);
        await _db.SaveChangesAsync();

        return (await GetByIdAsync(salon.Id))!;
    }

    public async Task<SalonDto?> UpdateAsync(int id, UpdateSalonDto dto)
    {
        // Deliberately doesn't touch seat layout — regenerating seats after
        // screenings exist against this salon would orphan BookingSeat rows.
        // Name and screen type are safe to rename freely.
        var salon = await _db.Salons.FirstOrDefaultAsync(s => s.Id == id);
        if (salon == null)
            return null;

        if (!Enum.TryParse<ScreenType>(dto.ScreenType, out var screenType))
            throw new InvalidBookingStateException($"'{dto.ScreenType}' is not a valid screen type.");

        salon.Name = dto.Name;
        salon.ScreenType = screenType;

        await _db.SaveChangesAsync();
        return await GetByIdAsync(salon.Id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var salon = await _db.Salons.FirstOrDefaultAsync(s => s.Id == id);
        if (salon == null)
            return false;

        var hasScreenings = await _db.Screenings.AnyAsync(s => s.SalonId == id);
        if (hasScreenings)
            throw new InvalidBookingStateException(
                "This salon has screenings scheduled against it and can't be deleted. Cancel or reassign them first.");

        // Seats cascade-delete automatically (Seat -> Salon is ON DELETE CASCADE).
        _db.Salons.Remove(salon);
        await _db.SaveChangesAsync();
        return true;
    }
}
