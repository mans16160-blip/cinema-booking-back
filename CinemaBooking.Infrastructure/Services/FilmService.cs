using CinemaBooking.Application.DTOs;
using CinemaBooking.Application.Interfaces;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.Services;

public class FilmService : IFilmService
{
    private readonly AppDbContext _db;

    public FilmService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<FilmDto>> GetAllAsync()
    {
        return await _db.Films
            .Where(f => f.IsActive)
            .OrderByDescending(f => f.ReleaseDate)
            .Select(f => new FilmDto
            {
                Id = f.Id,
                Title = f.Title,
                ReleaseDate = f.ReleaseDate,
                RuntimeMinutes = f.RuntimeMinutes,
                ThumbnailUrl = f.ThumbnailUrl,
                AgeRating = f.AgeRating,
                Genres = f.FilmGenres.Select(fg => fg.Genre.Name).ToList()
            })
            .ToListAsync();
    }

    public async Task<FilmDetailDto?> GetByIdAsync(int id)
    {
        return await _db.Films
            .Where(f => f.Id == id)
            .Select(f => new FilmDetailDto
            {
                Id = f.Id,
                Title = f.Title,
                ReleaseDate = f.ReleaseDate,
                RuntimeMinutes = f.RuntimeMinutes,
                ThumbnailUrl = f.ThumbnailUrl,
                TrailerUrl = f.TrailerUrl,
                Description = f.Description,
                AgeRating = f.AgeRating,
                Language = f.Language,
                Genres = f.FilmGenres.Select(fg => fg.Genre.Name).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<FilmDetailDto> CreateAsync(CreateFilmDto dto)
    {
        var film = new Film
        {
            Title = dto.Title,
            ReleaseDate = dto.ReleaseDate,
            RuntimeMinutes = dto.RuntimeMinutes,
            ThumbnailUrl = dto.ThumbnailUrl,
            TrailerUrl = dto.TrailerUrl,
            Description = dto.Description,
            AgeRating = dto.AgeRating,
            Language = dto.Language,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var genreId in dto.GenreIds)
        {
            film.FilmGenres.Add(new FilmGenre { GenreId = genreId });
        }

        _db.Films.Add(film);
        await _db.SaveChangesAsync();

        return (await GetByIdAsync(film.Id))!;
    }

    public async Task<FilmDetailDto?> UpdateAsync(int id, UpdateFilmDto dto)
    {
        var film = await _db.Films
            .Include(f => f.FilmGenres)
            .FirstOrDefaultAsync(f => f.Id == id && f.IsActive);

        if (film == null) return null;

        film.Title = dto.Title;
        film.ReleaseDate = dto.ReleaseDate;
        film.RuntimeMinutes = dto.RuntimeMinutes;
        film.ThumbnailUrl = dto.ThumbnailUrl;
        film.TrailerUrl = dto.TrailerUrl;
        film.Description = dto.Description;
        film.AgeRating = dto.AgeRating;
        film.Language = dto.Language;

        film.FilmGenres.Clear();
        foreach (var genreId in dto.GenreIds)
        {
            film.FilmGenres.Add(new FilmGenre { FilmId = id, GenreId = genreId });
        }

        await _db.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var film = await _db.Films.FirstOrDefaultAsync(f => f.Id == id && f.IsActive);
        if (film == null) return false;

        // Soft delete: keeps history for existing bookings/screenings intact
        // while removing the film from the public catalogue.
        film.IsActive = false;
        await _db.SaveChangesAsync();
        return true;
    }
}
