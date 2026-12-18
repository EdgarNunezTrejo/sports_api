using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using sports_api.DTOs;
using sports_api.Services;

namespace sports_api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = "Player,Admin")]
public class SportController(SportService sportService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<SportResponseDto>>> GetSports()
    {
        var sports = await sportService.GetAllSportsAsync();

        var result = sports.Select(s => s.ToDto()).ToList();

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SportResponseDto>> GetSport(Guid id)
    {
        var sport = await sportService.GetSportByIdAsync(id);

        if (sport == null)
            return NotFound();

        return Ok(sport.ToDto());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SportResponseDto>> CreateSport(CreateSportDto dto)
    {
        var sport = await sportService.CreateSportAsync(dto.Name, dto.Slug);

        return CreatedAtAction(nameof(GetSport), new { id = sport.Id },
            sport.ToDto());
    }
}