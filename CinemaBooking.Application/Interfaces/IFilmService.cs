using CinemaBooking.Application.DTOs;

namespace CinemaBooking.Application.Interfaces;

public interface IFilmService
{
    Task<List<FilmDto>> GetAllAsync();
    Task<FilmDetailDto?> GetByIdAsync(int id);
    Task<FilmDetailDto> CreateAsync(CreateFilmDto dto);
    Task<FilmDetailDto?> UpdateAsync(int id, UpdateFilmDto dto);
    Task<bool> DeleteAsync(int id);
}
