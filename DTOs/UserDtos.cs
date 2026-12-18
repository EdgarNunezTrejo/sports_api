namespace sports_api.DTOs;

/// <summary>The authenticated user's profile plus every team they play on.</summary>
public class MeResponseDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public List<MembershipDto> Memberships { get; set; } = [];
}

/// <summary>One player record of the user: which team/league and with what role.</summary>
public class MembershipDto
{
    public Guid PlayerId { get; set; }
    public bool IsLeader { get; set; }
    public string Status { get; set; } = string.Empty;
    public Guid? PositionId { get; set; }
    public string? PositionName { get; set; }
    public Guid TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string TeamLogoUrl { get; set; } = string.Empty;
    public Guid LeagueId { get; set; }
    public string LeagueName { get; set; } = string.Empty;
    public string SportSlug { get; set; } = string.Empty;
}
