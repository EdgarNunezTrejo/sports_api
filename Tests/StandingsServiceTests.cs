using Moq;
using sports_api.Interfaces;
using sports_api.Models;
using sports_api.Services;
using Xunit;
using Match = sports_api.Models.Match;

namespace Tests;

public class StandingsServiceTests
{
    private static Team T(string name) => new() { Name = name };

    private static Match Played(Team home, Team away, int homeScore, int awayScore, MatchStatus status = MatchStatus.Played)
    {
        var m = new Match { HomeTeamId = home.Id, AwayTeamId = away.Id, Status = status };
        m.Events.AddRange(Enumerable.Range(0, homeScore).Select(_ => new MatchEvent { TeamId = home.Id, Points = 1 }));
        m.Events.AddRange(Enumerable.Range(0, awayScore).Select(_ => new MatchEvent { TeamId = away.Id, Points = 1 }));
        // Cards don't score.
        m.Events.Add(new MatchEvent { TeamId = home.Id, Type = EventType.Card, Points = 0 });
        return m;
    }

    [Fact]
    public void Compute_CountsWinsDrawsLossesAndPoints()
    {
        var a = T("Alpha"); var b = T("Bravo"); var c = T("Charlie");
        var matches = new[]
        {
            Played(a, b, 2, 1), // A win
            Played(b, c, 1, 1), // draw
            Played(c, a, 0, 3), // A win
        };

        var table = StandingsService.Compute([a, b, c], matches);

        var first = table[0];
        Assert.Equal(a.Id, first.TeamId);
        Assert.Equal((1, 2, 2, 0, 0, 6), (first.Position, first.Played, first.Won, first.Drawn, first.Lost, first.Points));
        Assert.Equal(5 - 1, first.PointDifference);

        var bRow = table.Single(r => r.TeamId == b.Id);
        Assert.Equal((2, 0, 1, 1, 1), (bRow.Played, bRow.Won, bRow.Drawn, bRow.Lost, bRow.Points));
    }

    [Fact]
    public void Compute_IgnoresNonPlayedMatches_AndIncludesTeamsWithoutGames()
    {
        var a = T("Alpha"); var b = T("Bravo");
        var matches = new[]
        {
            Played(a, b, 5, 0, MatchStatus.InProgress),
            Played(a, b, 5, 0, MatchStatus.Scheduled),
        };

        var table = StandingsService.Compute([a, b], matches);

        Assert.Equal(2, table.Count);
        Assert.All(table, r => Assert.Equal(0, r.Played));
    }

    [Fact]
    public void Compute_BreaksTiesByPointDifferenceThenScoredThenName()
    {
        var a = T("Alpha"); var b = T("Bravo"); var c = T("Charlie"); var d = T("Delta");
        var matches = new[]
        {
            Played(b, d, 3, 0), // B: +3
            Played(a, c, 1, 0), // A: +1
        };

        var table = StandingsService.Compute([a, b, c, d], matches);

        Assert.Equal(new[] { "Bravo", "Alpha", "Charlie", "Delta" }, table.Select(r => r.TeamName));
        Assert.Equal(new[] { 1, 2, 3, 4 }, table.Select(r => r.Position));
    }

    [Fact]
    public async Task GetStandingsAsync_WhenLeagueMissing_ReturnsNull()
    {
        var leagues = new Mock<ILeagueRepository>();
        leagues.Setup(r => r.ExistsAsync(It.IsAny<Guid>())).ReturnsAsync(false);
        var sut = new StandingsService(leagues.Object, Mock.Of<ITeamRepository>(), Mock.Of<IMatchRepository>());

        Assert.Null(await sut.GetStandingsAsync(Guid.NewGuid()));
    }
}
