using CinemaBooking.Application.DTOs;
using CinemaBooking.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FilmsController : ControllerBase
{
    private readonly IFilmService _filmService;
    private readonly IScreeningService _screeningService;

    public FilmsController(IFilmService filmService, IScreeningService screeningService)
    {
        _filmService = filmService;
        _screeningService = screeningService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var films = await _filmService.GetAllAsync();
        return Ok(films);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var film = await _filmService.GetByIdAsync(id);
        if (film == null) return NotFound();
        return Ok(film);
    }

    [HttpGet("{id}/screenings")]
    public async Task<IActionResult> GetScreenings(int id)
    {
        var film = await _filmService.GetByIdAsync(id);
        if (film == null) return NotFound();

        var screenings = await _screeningService.GetByFilmIdAsync(id);
        return Ok(screenings);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFilmDto dto)
    {
        var film = await _filmService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = film.Id }, film);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateFilmDto dto)
    {
        var film = await _filmService.UpdateAsync(id, dto);
        if (film == null) return NotFound();
        return Ok(film);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _filmService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
