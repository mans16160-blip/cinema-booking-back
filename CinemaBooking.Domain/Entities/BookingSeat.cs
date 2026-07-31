using CinemaBooking.Domain.Enums;

namespace CinemaBooking.Domain.Entities;

public class BookingSeat
{
    public int Id { get; set; }

    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;

    public int ScreeningId { get; set; }
    public Screening Screening { get; set; } = null!;

    public int SeatId { get; set; }
    public Seat Seat { get; set; } = null!;

    public decimal Price { get; set; }
    public BookingSeatStatus Status { get; set; } = BookingSeatStatus.Held;
}
