namespace sports_api.DTOs;

/// <summary>One row of a league table.</summary>
public class StandingRowDto
{
    public int Position { get; set; }
    public Guid TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string TeamLogoUrl { get; set; } = string.Empty;
    public int Played { get; set; }
    public int Won { get; set; }
    public int Drawn { get; set; }
    public int Lost { get; set; }
    public int PointsFor { get; set; }
    public int PointsAgainst { get; set; }
    public int PointDifference => PointsFor - PointsAgainst;
    public int Points { get; set; }
}
