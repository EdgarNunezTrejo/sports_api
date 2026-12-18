namespace sports_api.DTOs;

public class MatchResponseDto
{
    public Guid Id { get; set; }
    public Guid LeagueId { get; set; }
    public Guid HomeTeamId { get; set; }
    public Guid AwayTeamId { get; set; }
    public string HomeTeamName { get; set; } = string.Empty;
    public string AwayTeamName { get; set; } = string.Empty;
    public string HomeTeamLogoUrl { get; set; } = string.Empty;
    public string AwayTeamLogoUrl { get; set; } = string.Empty;
    public DateTime ScheduledDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Venue { get; set; } = string.Empty;
    public DateTime? StartedAt { get; set; }
    public int HomeScore { get; set; }
    public int AwayScore { get; set; }
}

public class CreateMatchDto
{
    public Guid LeagueId { get; set; }
    public Guid HomeTeamId { get; set; }
    public Guid AwayTeamId { get; set; }
    public DateTime ScheduledDate { get; set; }
    public string Venue { get; set; } = string.Empty;
}