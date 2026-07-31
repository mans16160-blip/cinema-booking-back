using CinemaBooking.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CinemaBooking.Infrastructure.BackgroundJobs;

// Runs every minute, expires any Pending bookings whose hold window has
// passed, and releases their seats back to the pool. This is what makes
// the seat-locking mechanism self-healing: a customer who abandons
// checkout doesn't block the seat forever.
public class BookingExpiryService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<BookingExpiryService> _logger;
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    public BookingExpiryService(IServiceScopeFactory scopeFactory, ILogger<BookingExpiryService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();
                var expiredCount = await bookingService.ExpirePendingBookingsAsync();

                if (expiredCount > 0)
                    _logger.LogInformation("Expired {Count} pending booking(s).", expiredCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while expiring pending bookings.");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }
}
