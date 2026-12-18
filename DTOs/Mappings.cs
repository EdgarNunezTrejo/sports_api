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

    /// <summary>Maps a player. Load <c>Position</c> for PositionName.</summary>
    public static PlayerResponseDto ToDto(this Player p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        IsLeader = p.IsLeader,
        TeamId = p.TeamId,
        PositionId = p.PositionId,
        PositionName = p.Position?.Name,
        Status = p.Status.ToString(),
    };

    /// <summary>Maps a match.</summary>
    public static MatchResponseDto ToDto(this Match m) => new()
    {
        Id = m.Id,
        LeagueId = m.LeagueId,
        HomeTeamId = m.HomeTeamId,
        AwayTeamId = m.AwayTeamId,
        HomeTeamName = m.HomeTeam?.Name ?? string.Empty,
        AwayTeamName = m.AwayTeam?.Name ?? string.Empty,
        HomeTeamLogoUrl = m.HomeTeam?.LogoUrl ?? string.Empty,
        AwayTeamLogoUrl = m.AwayTeam?.LogoUrl ?? string.Empty,
        ScheduledDate = m.ScheduledDate,
        Status = m.Status.ToString(),
        Venue = m.Venue,
        StartedAt = m.StartedAt,
        HomeScore = m.Events.Where(e => e.TeamId == m.HomeTeamId).Sum(e => e.Points),
        AwayScore = m.Events.Where(e => e.TeamId == m.AwayTeamId).Sum(e => e.Points),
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
        TeamAName = c.TeamA?.Name ?? string.Empty,
        TeamBName = c.TeamB?.Name ?? string.Empty,
        TeamALogoUrl = c.TeamA?.LogoUrl ?? string.Empty,
        TeamBLogoUrl = c.TeamB?.LogoUrl ?? string.Empty,
        LastMessage = c.Messages.FirstOrDefault()?.Content,
        LastMessageAt = c.Messages.FirstOrDefault()?.SentAt,
    };

    /// <summary>Maps a chat message.</summary>
    public static ChatMessageResponseDto ToDto(this ChatMessage m) => new()
    {
        Id = m.Id,
        ConversationId = m.ConversationId,
        SenderPlayerId = m.SenderPlayerId,
        SenderName = m.SenderPlayer?.Name ?? string.Empty,
        SenderTeamId = m.SenderPlayer?.TeamId,
        Content = m.Content,
        SentAt = m.SentAt,
        ReadAt = m.ReadAt,
    };
}
