namespace CinemaBooking.Application.Exceptions;

// Base type for exceptions that should be translated into specific
// HTTP status codes by the global exception middleware, rather than
// bubbling up as generic 500s.
public abstract class AppException : Exception
{
    protected AppException(string message) : base(message) { }
}

public class SeatUnavailableException : AppException
{
    public SeatUnavailableException(IEnumerable<int> seatIds)
        : base($"The following seats are no longer available: {string.Join(", ", seatIds)}") { }
}

public class BookingNotFoundException : AppException
{
    public BookingNotFoundException(int bookingId)
        : base($"Booking {bookingId} was not found.") { }
}

public class BookingExpiredException : AppException
{
    public BookingExpiredException(int bookingId)
        : base($"Booking {bookingId} has expired and can no longer be confirmed.") { }
}

public class InvalidBookingStateException : AppException
{
    public InvalidBookingStateException(string message) : base(message) { }
}

public class NotFoundException : AppException
{
    public NotFoundException(string message) : base(message) { }
}

public class UnauthorizedAccessAppException : AppException
{
    public UnauthorizedAccessAppException(string message) : base(message) { }
}

public class AuthenticationFailedException : AppException
{
    public AuthenticationFailedException(string message) : base(message) { }
}
