namespace CinemaBooking.Domain.Entities;

public class Film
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
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public ICollection<FilmGenre> FilmGenres { get; set; } = new List<FilmGenre>();
    public ICollection<Screening> Screenings { get; set; } = new List<Screening>();
}
