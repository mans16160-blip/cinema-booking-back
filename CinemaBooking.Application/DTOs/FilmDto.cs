namespace CinemaBooking.Application.DTOs;

public class FilmDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly ReleaseDate { get; set; }
    public int RuntimeMinutes { get; set; }
    public string? ThumbnailUrl { get; set; }
    public string? AgeRating { get; set; }
    public List<string> Genres { get; set; } = new();
}

public class FilmDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly ReleaseDate { get; set; }
    public int RuntimeMinutes { get; set; }
    public string? ThumbnailUrl { get; set; }
    public string? TrailerUrl { get; set; }
    public string? Description { get; set; }
    public string? AgeRating { get; set; }
    public string? Language { get; set; }
    public List<string> Genres { get; set; } = new();
}

public class CreateFilmDto
{
    public string Title { get; set; } = string.Empty;
    public DateOnly ReleaseDate { get; set; }
    public int RuntimeMinutes { get; set; }
    public string? ThumbnailUrl { get; set; }
    public string? TrailerUrl { get; set; }
    public string? Description { get; set; }
    public string? AgeRating { get; set; }
    public string? Language { get; set; }
    public List<int> GenreIds { get; set; } = new();
}

public class UpdateFilmDto
{
    public string Title { get; set; } = string.Empty;
    public DateOnly ReleaseDate { get; set; }
    public int RuntimeMinutes { get; set; }
    public string? ThumbnailUrl { get; set; }
    public string? TrailerUrl { get; set; }
    public string? Description { get; set; }
    public string? AgeRating { get; set; }
    public string? Language { get; set; }
    public List<int> GenreIds { get; set; } = new();
}
