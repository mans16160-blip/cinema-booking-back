using CinemaBooking.Domain.Enums;

namespace CinemaBooking.Domain.Entities;

public class Seat
{
    public int Id { get; set; }

    public int SalonId { get; set; }
    public Salon Salon { get; set; } = null!;

    public string RowLabel { get; set; } = string.Empty;
    public int SeatNumber { get; set; }
    public SeatType SeatType { get; set; } = SeatType.Standard;

    public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
}
