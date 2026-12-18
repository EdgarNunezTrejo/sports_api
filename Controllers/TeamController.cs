using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using sports_api.DTOs;
using sports_api.Services;

namespace sports_api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = "Player,Admin")]
public class TeamController(TeamService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TeamResponseDto>>> GetTeams()
    {
        var teams = await service.GetAllTeamsAsync();
        var result = teams.Select(
            t => t.ToDto()
        ).ToList();
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TeamResponseDto>> GetTeam(Guid id)
    {
        var team = await service.GetTeamByIdAsync(id);

        if (team == null)
        {
            return NotFound();
        }

        return Ok(team.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<TeamResponseDto>> CreateTeam(CreateTeamDto dto)
    {
        var team = await service.CreateTeamAsync(dto.Name, dto.LeagueId, dto.LogoUrl);

        if (team == null)
        {
            return BadRequest("League does not exists.");
        }

        return CreatedAtAction(nameof(GetTeam), new { id = team.Id }, team.ToDto());
    }
}
