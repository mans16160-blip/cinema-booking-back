using CinemaBooking.Application.DTOs;

namespace CinemaBooking.Application.Interfaces;

public interface ISalonService
{
    Task<List<SalonDto>> GetAllAsync();
    Task<SalonDto?> GetByIdAsync(int id);
    Task<SalonDto> CreateAsync(CreateSalonDto dto);
    Task<SalonDto?> UpdateAsync(int id, UpdateSalonDto dto);
    Task<bool> DeleteAsync(int id);
}
