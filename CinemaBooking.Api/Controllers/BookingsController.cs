using System.Security.Claims;
using CinemaBooking.Application.DTOs;
using CinemaBooking.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingDto dto)
    {
        var booking = await _bookingService.CreateBookingAsync(CurrentUserId, dto);
        return CreatedAtAction(nameof(GetMine), new { }, booking);
    }

    [HttpPost("{id}/confirm")]
    public async Task<IActionResult> Confirm(int id, [FromBody] PaymentConfirmationDto payment)
    {
        var booking = await _bookingService.ConfirmBookingAsync(CurrentUserId, id, payment);
        return Ok(booking);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Cancel(int id)
    {
        await _bookingService.CancelBookingAsync(CurrentUserId, id);
        return NoContent();
    }

    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        var bookings = await _bookingService.GetMyBookingsAsync(CurrentUserId);
        return Ok(bookings);
    }
}
