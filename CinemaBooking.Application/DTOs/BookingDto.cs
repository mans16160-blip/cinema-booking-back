namespace CinemaBooking.Application.DTOs;

public class CreateBookingDto
{
    public int ScreeningId { get; set; }
    public List<int> SeatIds { get; set; } = new();
    public string? PromoCode { get; set; }
}

public class BookingDto
{
    public int Id { get; set; }
    public int ScreeningId { get; set; }
    public string FilmTitle { get; set; } = string.Empty;
    public DateTime ScreeningStart { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public List<BookingSeatDto> Seats { get; set; } = new();
}

public class BookingSeatDto
{
    public int SeatId { get; set; }
    public string RowLabel { get; set; } = string.Empty;
    public int SeatNumber { get; set; }
    public decimal Price { get; set; }
}

public class PaymentConfirmationDto
{
    public string Provider { get; set; } = "Stripe";
    public string ProviderTransactionId { get; set; } = string.Empty;
}
