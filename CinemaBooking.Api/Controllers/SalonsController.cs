using CinemaBooking.Application.DTOs;
using CinemaBooking.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalonsController : ControllerBase
{
    private readonly ISalonService _salonService;

    public SalonsController(ISalonService salonService)
    {
        _salonService = salonService;
    }

    // Public read — the frontend needs salon names/ids to build the
    // "schedule a screening" form without requiring an admin token just to
    // browse what venues exist.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var salons = await _salonService.GetAllAsync();
        return Ok(salons);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var salon = await _salonService.GetByIdAsync(id);
        if (salon == null) return NotFound();
        return Ok(salon);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSalonDto dto)
    {
        var salon = await _salonService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = salon.Id }, salon);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSalonDto dto)
    {
        var salon = await _salonService.UpdateAsync(id, dto);
        if (salon == null) return NotFound();
        return Ok(salon);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _salonService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
