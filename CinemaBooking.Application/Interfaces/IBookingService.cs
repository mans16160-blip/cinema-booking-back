using CinemaBooking.Application.DTOs;

namespace CinemaBooking.Application.Interfaces;

public interface IBookingService
{
    Task<BookingDto> CreateBookingAsync(int userId, CreateBookingDto dto);
    Task<BookingDto> ConfirmBookingAsync(int userId, int bookingId, PaymentConfirmationDto payment);
    Task CancelBookingAsync(int userId, int bookingId);
    Task<List<BookingDto>> GetMyBookingsAsync(int userId);
    Task<int> ExpirePendingBookingsAsync();
}
