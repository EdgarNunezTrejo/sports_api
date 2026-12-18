using sports_api.Models;

namespace sports_api.DTOs;

/// <summary>Entity → response DTO mappings shared by controllers and hubs.</summary>
public static class Mappings
{
    /// <summary>Maps a league. Load <c>Sport</c> and <c>Teams</c> for SportName/SportSlug/TeamCount.</summary>
    public static LeagueResponseDto ToDto(this League l) => new()
    {
        Id = l.Id,
        Name = l.Name,
        Season = l.Season,
        StartDate = l.StartDate,
        EndDate = l.EndDate,
        ImageUrl = l.ImageUrl,
        SportId = l.SportId,
        SportName = l.Sport?.Name ?? string.Empty,
        SportSlug = l.Sport?.Slug ?? string.Empty,
        IsPublic = l.IsPublic,
        MaxTeams = l.MaxTeams,
        MaxPlayersPerTeam = l.MaxPlayersPerTeam,
        TeamCount = l.Teams.Count,
    };

    /// <summary>Maps a sport.</summary>
    public static SportResponseDto ToDto(this Sport s) => new()
    {
        Id = s.Id,
        Name = s.Name,
        Slug = s.Slug,
    };

    /// <summary>Maps a team.</summary>
    public static TeamResponseDto ToDto(this Team t) => new()
    {
        Id = t.Id,
        Name = t.Name,
        InviteCode = t.InviteCode,
        LeagueId = t.LeagueId,
        LogoUrl = t.LogoUrl,
    };

    /// <summary>Maps a match.</summary>
    public static MatchResponseDto ToDto(this Match m) => new()
    {
        Id = m.Id,
        LeagueId = m.LeagueId,
        HomeTeamId = m.HomeTeamId,
        AwayTeamId = m.AwayTeamId,
        ScheduledDate = m.ScheduledDate,
        Status = m.Status.ToString(),
        Venue = m.Venue,
        StartedAt = m.StartedAt,
    };

    /// <summary>Maps a match event.</summary>
    public static MatchEventResponseDto ToDto(this MatchEvent e) => new()
    {
        Id = e.Id,
        MatchId = e.MatchId,
        TeamId = e.TeamId,
        PlayerId = e.PlayerId,
        Type = e.Type.ToString(),
        Points = e.Points,
        Minute = e.Minute,
        CardColor = e.CardColor?.ToString(),
        Description = e.Description,
    };

    /// <summary>Maps a conversation.</summary>
    public static ConversationResponseDto ToDto(this Conversation c) => new()
    {
        Id = c.Id,
        TeamAId = c.TeamAId,
        TeamBId = c.TeamBId,
        MatchId = c.MatchId,
    };

    /// <summary>Maps a chat message.</summary>
    public static ChatMessageResponseDto ToDto(this ChatMessage m) => new()
    {
        Id = m.Id,
        ConversationId = m.ConversationId,
        SenderPlayerId = m.SenderPlayerId,
        Content = m.Content,
        SentAt = m.SentAt,
        ReadAt = m.ReadAt,
    };
}
