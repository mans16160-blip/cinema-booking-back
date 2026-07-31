using CinemaBooking.Application.DTOs;

namespace CinemaBooking.Application.Interfaces;

public interface IScreeningService
{
    Task<List<ScreeningDto>> GetByFilmIdAsync(int filmId);
    Task<List<ScreeningDto>> GetAllAsync();
    Task<SeatMapDto?> GetSeatMapAsync(int screeningId);
    Task<ScreeningDto> CreateAsync(CreateScreeningDto dto);
    Task<ScreeningDto?> UpdateAsync(int id, UpdateScreeningDto dto);
    Task<bool> DeleteAsync(int id);
    Task<ScreeningOccupancyDto?> GetOccupancyAsync(int screeningId);
}
