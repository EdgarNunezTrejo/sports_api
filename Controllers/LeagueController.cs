using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using sports_api.DTOs;
using sports_api.Models;
using sports_api.Services;

namespace sports_api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = "Player,Admin")]
public class LeagueController(LeagueService leagueService, StandingsService standingsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<LeagueResponseDto>>> GetLeagues()
    {
        var leagues = await leagueService.GetAllAsync();
        return Ok(leagues.Select(l => l.ToDto()).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LeagueResponseDto>> GetLeague(Guid id)
    {
        var league = await leagueService.GetByIdAsync(id);
        if (league == null)
        {
            return NotFound();
        }
        return Ok(league.ToDto());
    }

    /// <summary>GET /api/v1/league/{id}/standings — league table computed from played matches.</summary>
    [HttpGet("{id:guid}/standings")]
    public async Task<ActionResult<List<StandingRowDto>>> GetStandings(Guid id)
    {
        var standings = await standingsService.GetStandingsAsync(id);
        if (standings == null)
            return NotFound();

        return Ok(standings);
    }
}
