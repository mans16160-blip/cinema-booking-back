using CinemaBooking.Domain.Enums;

namespace CinemaBooking.Domain.Entities;

public class Screening
{
    public int Id { get; set; }

    public int FilmId { get; set; }
    public Film Film { get; set; } = null!;

    public int SalonId { get; set; }
    public Salon Salon { get; set; } = null!;

    public DateTime StartDateTime { get; set; }
    public string? Language { get; set; }
    public string? Subtitles { get; set; }
    public decimal BasePrice { get; set; }
    public ScreeningStatus Status { get; set; } = ScreeningStatus.Scheduled;
    public DateTime CreatedAt { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
}
