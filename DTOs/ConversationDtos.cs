namespace sports_api.DTOs;

public class ConversationResponseDto
{
    public Guid Id { get; set; }
    public Guid TeamAId { get; set; }
    public Guid TeamBId { get; set; }
    public Guid? MatchId { get; set; }
    public string TeamAName { get; set; } = string.Empty;
    public string TeamBName { get; set; } = string.Empty;
    public string TeamALogoUrl { get; set; } = string.Empty;
    public string TeamBLogoUrl { get; set; } = string.Empty;
    public string? LastMessage { get; set; }
    public DateTime? LastMessageAt { get; set; }
}

public class CreateConversationDto
{
    public Guid TeamAId { get; set; }
    public Guid TeamBId { get; set; }
    public Guid? MatchId { get; set; }
}

public class ChatMessageResponseDto
{
    public Guid Id { get; set; }
    public Guid ConversationId { get; set; }
    public Guid SenderPlayerId { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public Guid? SenderTeamId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public DateTime? ReadAt { get; set; }
}

public class SendMessageDto
{
    public Guid SenderPlayerId { get; set; }
    public string Content { get; set; } = string.Empty;
}