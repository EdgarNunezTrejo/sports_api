namespace sports_api.DTOs;

/// <summary>League as returned to clients. Flat shape: no navigation cycles.</summary>
public class LeagueResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Season { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public Guid SportId { get; set; }
    public string SportName { get; set; } = string.Empty;
    public string SportSlug { get; set; } = string.Empty;
    public bool IsPublic { get; set; }
    public int MaxTeams { get; set; }
    public int MaxPlayersPerTeam { get; set; }
    public int TeamCount { get; set; }
}
