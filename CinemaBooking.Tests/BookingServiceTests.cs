using CinemaBooking.Application.DTOs;
using CinemaBooking.Application.Exceptions;
using CinemaBooking.Domain.Entities;
using CinemaBooking.Domain.Enums;
using CinemaBooking.Infrastructure.Persistence;
using CinemaBooking.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CinemaBooking.Tests;

public class BookingServiceTests
{
    private static AppDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new AppDbContext(options);
    }

    private static async Task<(int screeningId, int seatId, int userId)> SeedBasicData(AppDbContext db)
    {
        var salon = new Salon { Name = "Salon 1", Capacity = 1, ScreenType = ScreenType.Standard };
        db.Salons.Add(salon);

        var seat = new Seat { Salon = salon, RowLabel = "A", SeatNumber = 1, SeatType = SeatType.Standard };
        db.Seats.Add(seat);

        var film = new Film { Title = "Test Film", ReleaseDate = new DateOnly(2020, 1, 1), RuntimeMinutes = 100, CreatedAt = DateTime.UtcNow };
        db.Films.Add(film);

        var screening = new Screening
        {
            Film = film,
            Salon = salon,
            StartDateTime = DateTime.UtcNow.AddDays(1),
            BasePrice = 10m,
            Status = ScreeningStatus.Scheduled,
            CreatedAt = DateTime.UtcNow
        };
        db.Screenings.Add(screening);

        var user = new User { Email = "test@example.com", PasswordHash = "x", FullName = "Test User", Role = UserRole.Customer, CreatedAt = DateTime.UtcNow };
        db.Users.Add(user);

        await db.SaveChangesAsync();

        return (screening.Id, seat.Id, user.Id);
    }

    [Fact]
    public async Task CreateBookingAsync_HoldsSeat_WhenAvailable()
    {
        var dbName = Guid.NewGuid().ToString();
        await using var db = CreateContext(dbName);
        var (screeningId, seatId, userId) = await SeedBasicData(db);

        var service = new BookingService(db);
        var dto = new CreateBookingDto { ScreeningId = screeningId, SeatIds = new List<int> { seatId } };

        var result = await service.CreateBookingAsync(userId, dto);

        Assert.Equal("Pending", result.Status);
        Assert.Single(result.Seats);
        Assert.Equal(10m, result.TotalPrice);
    }

    [Fact]
    public async Task CreateBookingAsync_ThrowsSeatUnavailable_WhenSeatAlreadyHeld()
    {
        var dbName = Guid.NewGuid().ToString();
        await using var db = CreateContext(dbName);
        var (screeningId, seatId, userId) = await SeedBasicData(db);

        var service = new BookingService(db);
        var dto = new CreateBookingDto { ScreeningId = screeningId, SeatIds = new List<int> { seatId } };

        // First booking succeeds and holds the seat
        await service.CreateBookingAsync(userId, dto);

        // Second attempt on the same seat should be rejected
        await Assert.ThrowsAsync<SeatUnavailableException>(
            () => service.CreateBookingAsync(userId, dto));
    }

    [Fact]
    public async Task ExpirePendingBookingsAsync_ReleasesSeat_AfterHoldWindowPasses()
    {
        var dbName = Guid.NewGuid().ToString();
        await using var db = CreateContext(dbName);
        var (screeningId, seatId, userId) = await SeedBasicData(db);

        var service = new BookingService(db);
        var dto = new CreateBookingDto { ScreeningId = screeningId, SeatIds = new List<int> { seatId } };
        var booking = await service.CreateBookingAsync(userId, dto);

        // Manually push the expiry into the past to simulate time passing
        var entity = await db.Bookings.FirstAsync(b => b.Id == booking.Id);
        entity.ExpiresAt = DateTime.UtcNow.AddMinutes(-1);
        await db.SaveChangesAsync();

        var expiredCount = await service.ExpirePendingBookingsAsync();
        Assert.Equal(1, expiredCount);

        // Seat should now be bookable again by someone else
        var secondBooking = await service.CreateBookingAsync(userId, dto);
        Assert.Equal("Pending", secondBooking.Status);
    }

    [Fact]
    public async Task ConfirmBookingAsync_ThrowsBookingExpired_WhenPastHoldWindow()
    {
        var dbName = Guid.NewGuid().ToString();
        await using var db = CreateContext(dbName);
        var (screeningId, seatId, userId) = await SeedBasicData(db);

        var service = new BookingService(db);
        var dto = new CreateBookingDto { ScreeningId = screeningId, SeatIds = new List<int> { seatId } };
        var booking = await service.CreateBookingAsync(userId, dto);

        var entity = await db.Bookings.FirstAsync(b => b.Id == booking.Id);
        entity.ExpiresAt = DateTime.UtcNow.AddMinutes(-1);
        await db.SaveChangesAsync();

        var payment = new PaymentConfirmationDto { Provider = "Stripe", ProviderTransactionId = "pi_test" };

        await Assert.ThrowsAsync<BookingExpiredException>(
            () => service.ConfirmBookingAsync(userId, booking.Id, payment));
    }
}
