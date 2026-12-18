using sports_api.Models;
using sports_api.Interfaces;

namespace sports_api.Services;

public class MatchService(
    IMatchRepository matchRepository,
    ITeamRepository teamRepository,
    ILeagueRepository leagueRepository)
{
    public async Task<List<Match>> GetAllMatchesAsync()
    {
        return await matchRepository.GetAllAsync();
    }

    /// <summary>Matches filtered by league and/or team, with events loaded so scores can be computed.</summary>
    public async Task<List<Match>> GetMatchesAsync(Guid? leagueId, Guid? teamId)
    {
        return await matchRepository.GetFilteredWithEventsAsync(leagueId, teamId);
    }

    /// <summary>Single match with home/away teams loaded (for names and logos).</summary>
    public async Task<Match?> GetMatchWithTeamsAsync(Guid id)
    {
        return await matchRepository.GetByIdWithTeamsAsync(id);
    }

    public async Task<Match?> GetMatchByIdAsync(Guid id)
    {
        return await matchRepository.GetByIdAsync(id);
    }

    public async Task<(Match? Match, string? Error)> CreateMatchAsync(
        Guid leagueId, Guid homeTeamId, Guid awayTeamId, DateTime scheduledDate, string venue = "")
    {
        if (homeTeamId == awayTeamId)
            return (null, "A team cannot play against itself");

        var leagueExists = await leagueRepository.ExistsAsync(leagueId);
        if (!leagueExists)
            return (null, "The specified league does not exist");
        var homeTeamLeagueId = await teamRepository.GetLeagueIdAsync(homeTeamId);
        if (homeTeamLeagueId == null)
            return (null, "The specified home team does not exist");

        var awayTeamLeagueId = await teamRepository.GetLeagueIdAsync(awayTeamId);
        if (awayTeamLeagueId == null)
            return (null, "The specified away team does not exist");
        if (homeTeamLeagueId != leagueId || awayTeamLeagueId != leagueId)
            return (null, "Both teams must belong to the specified league");

        var match = new Match
        {
            LeagueId = leagueId,
            HomeTeamId = homeTeamId,
            AwayTeamId = awayTeamId,
            ScheduledDate = scheduledDate,
            Status = MatchStatus.Scheduled,
            Venue = venue
        };

        var created = await matchRepository.CreateAsync(match);
        return (created, null);
    }
}