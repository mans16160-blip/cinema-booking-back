namespace CinemaBooking.Application.DTOs;

public class ScreeningDto
{
    public int Id { get; set; }
    public DateTime StartDateTime { get; set; }
    public string? Language { get; set; }
    public string? Subtitles { get; set; }
    public decimal BasePrice { get; set; }
    public string Status { get; set; } = string.Empty;

    public int SalonId { get; set; }
    public string SalonName { get; set; } = string.Empty;
    public string ScreenType { get; set; } = string.Empty;
}

public class CreateScreeningDto
{
    public int FilmId { get; set; }
    public int SalonId { get; set; }
    public DateTime StartDateTime { get; set; }
    public string? Language { get; set; }
    public string? Subtitles { get; set; }
    public decimal BasePrice { get; set; }
}

public class UpdateScreeningDto
{
    // FilmId and SalonId are deliberately not editable here — changing them
    // after seats may already be held/booked against this screening's salon
    // would orphan existing BookingSeat rows. Cancel and recreate instead.
    public DateTime StartDateTime { get; set; }
    public string? Language { get; set; }
    public string? Subtitles { get; set; }
    public decimal BasePrice { get; set; }
    public string Status { get; set; } = "Scheduled"; // Scheduled | Cancelled | Completed
}

public class ScreeningOccupancyDto
{
    public int ScreeningId { get; set; }
    public string FilmTitle { get; set; } = string.Empty;
    public DateTime StartDateTime { get; set; }
    public int TotalSeats { get; set; }
    public int BookedSeats { get; set; }
    public decimal Revenue { get; set; }
    public double OccupancyRate => TotalSeats == 0 ? 0 : (double)BookedSeats / TotalSeats * 100;
}
