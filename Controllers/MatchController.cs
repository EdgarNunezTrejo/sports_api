using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using sports_api.DTOs;
using sports_api.Services;

namespace sports_api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = "Player,Admin")]
public class MatchController(MatchService matchService, MatchEventService matchEventService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<MatchResponseDto>>> GetMatches(
        [FromQuery] Guid? leagueId, [FromQuery] Guid? teamId)
    {
        var matches = await matchService.GetMatchesAsync(leagueId, teamId);

        var result = matches.Select(m => m.ToDto()).ToList();

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MatchResponseDto>> GetMatch(Guid id)
    {
        var match = await matchService.GetMatchWithTeamsAsync(id);

        if (match == null)
            return NotFound();

        var (homeScore, awayScore) = await matchEventService.GetScoreAsync(id, match.HomeTeamId, match.AwayTeamId);
        var dto = match.ToDto();
        dto.HomeScore = homeScore;
        dto.AwayScore = awayScore;
        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<MatchResponseDto>> CreateMatch(CreateMatchDto dto)
    {
        var (match, error) = await matchService.CreateMatchAsync(
            dto.LeagueId, dto.HomeTeamId, dto.AwayTeamId, dto.ScheduledDate, dto.Venue);

        if (error != null)
            return BadRequest(error);

        return CreatedAtAction(nameof(GetMatch), new { id = match!.Id }, match.ToDto());
    }

    [HttpGet("{id:guid}/score")]
    public async Task<ActionResult<MatchScoreDto>> GetScore(Guid id)
    {
        var match = await matchService.GetMatchByIdAsync(id);
        if (match == null)
            return NotFound();

        var (homeScore, awayScore) = await matchEventService.GetScoreAsync(
            id, match.HomeTeamId, match.AwayTeamId);

        return Ok(new MatchScoreDto { HomeScore = homeScore, AwayScore = awayScore });
    }
}