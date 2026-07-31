using CinemaBooking.Application.DTOs;
using CinemaBooking.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScreeningsController : ControllerBase
{
    private readonly IScreeningService _screeningService;

    public ScreeningsController(IScreeningService screeningService)
    {
        _screeningService = screeningService;
    }

    [HttpGet("{id}/seats")]
    public async Task<IActionResult> GetSeatMap(int id)
    {
        var seatMap = await _screeningService.GetSeatMapAsync(id);
        if (seatMap == null) return NotFound();
        return Ok(seatMap);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var screenings = await _screeningService.GetAllAsync();
        return Ok(screenings);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateScreeningDto dto)
    {
        var screening = await _screeningService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetSeatMap), new { id = screening.Id }, screening);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateScreeningDto dto)
    {
        var screening = await _screeningService.UpdateAsync(id, dto);
        if (screening == null) return NotFound();
        return Ok(screening);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _screeningService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("{id}/occupancy")]
    public async Task<IActionResult> GetOccupancy(int id)
    {
        var occupancy = await _screeningService.GetOccupancyAsync(id);
        if (occupancy == null) return NotFound();
        return Ok(occupancy);
    }
}
