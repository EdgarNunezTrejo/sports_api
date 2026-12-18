using sports_api.DTOs;
using sports_api.Interfaces;
using sports_api.Models;

namespace sports_api.Services;

/// <summary>Computes league tables from played matches and their scoring events.</summary>
public class StandingsService(
    ILeagueRepository leagueRepository,
    ITeamRepository teamRepository,
    IMatchRepository matchRepository)
{
    /// <summary>Points awarded for a win.</summary>
    public const int WinPoints = 3;

    /// <summary>Points awarded for a draw. Sports without draws simply never produce one.</summary>
    public const int DrawPoints = 1;

    /// <summary>League table, or null when the league does not exist.</summary>
    public async Task<List<StandingRowDto>?> GetStandingsAsync(Guid leagueId)
    {
        if (!await leagueRepository.ExistsAsync(leagueId))
            return null;

        var teams = await teamRepository.GetByLeagueIdAsync(leagueId);
        var matches = await matchRepository.GetFilteredWithEventsAsync(leagueId, null);
        return Compute(teams, matches);
    }

    /// <summary>
    /// Pure table computation: every team appears (even with 0 games); only Played matches count.
    /// Sorted by points, point difference, points scored, then name.
    /// </summary>
    public static List<StandingRowDto> Compute(IEnumerable<Team> teams, IEnumerable<Match> matches)
    {
        var rows = teams.ToDictionary(t => t.Id, t => new StandingRowDto
        {
            TeamId = t.Id,
            TeamName = t.Name,
            TeamLogoUrl = t.LogoUrl
        });

        foreach (var match in matches.Where(m => m.Status == MatchStatus.Played))
        {
            if (!rows.TryGetValue(match.HomeTeamId, out var home) || !rows.TryGetValue(match.AwayTeamId, out var away))
                continue;

            var homeScore = match.Events.Where(e => e.TeamId == match.HomeTeamId).Sum(e => e.Points);
            var awayScore = match.Events.Where(e => e.TeamId == match.AwayTeamId).Sum(e => e.Points);

            home.Played++; away.Played++;
            home.PointsFor += homeScore; home.PointsAgainst += awayScore;
            away.PointsFor += awayScore; away.PointsAgainst += homeScore;

            if (homeScore > awayScore) { home.Won++; away.Lost++; }
            else if (homeScore < awayScore) { away.Won++; home.Lost++; }
            else { home.Drawn++; away.Drawn++; }
        }

        var ordered = rows.Values
            .Select(r => { r.Points = r.Won * WinPoints + r.Drawn * DrawPoints; return r; })
            .OrderByDescending(r => r.Points)
            .ThenByDescending(r => r.PointDifference)
            .ThenByDescending(r => r.PointsFor)
            .ThenBy(r => r.TeamName, StringComparer.OrdinalIgnoreCase)
            .ToList();

        for (var i = 0; i < ordered.Count; i++)
            ordered[i].Position = i + 1;

        return ordered;
    }
}
