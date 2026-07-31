using System.Net;
using System.Text.Json;
using CinemaBooking.Application.Exceptions;

namespace CinemaBooking.Api.Middleware;

// Central place that converts domain exceptions into proper HTTP status
// codes with a consistent JSON body, instead of every controller action
// needing its own try/catch.
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var (statusCode, title) = ex switch
            {
                SeatUnavailableException => (HttpStatusCode.Conflict, "Seat conflict"),
                BookingExpiredException => (HttpStatusCode.Conflict, "Booking expired"),
                BookingNotFoundException => (HttpStatusCode.NotFound, "Not found"),
                NotFoundException => (HttpStatusCode.NotFound, "Not found"),
                InvalidBookingStateException => (HttpStatusCode.BadRequest, "Invalid request"),
                UnauthorizedAccessAppException => (HttpStatusCode.Forbidden, "Forbidden"),
                AuthenticationFailedException => (HttpStatusCode.Unauthorized, "Authentication failed"),
                _ => (HttpStatusCode.InternalServerError, "Internal server error")
            };

            if (statusCode == HttpStatusCode.InternalServerError)
                _logger.LogError(ex, "Unhandled exception");

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var body = JsonSerializer.Serialize(new
            {
                title,
                status = (int)statusCode,
                detail = ex is AppException ? ex.Message : "An unexpected error occurred."
            });

            await context.Response.WriteAsync(body);
        }
    }
}
