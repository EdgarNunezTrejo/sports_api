using sports_api.Models;
using sports_api.Interfaces;
namespace sports_api.Services;

/// <summary>Outcome category of a chat operation, so controllers can map it to an HTTP status.</summary>
public enum ChatError
{
    None,
    NotFound,
    Forbidden,
    Invalid
}

public class ConversationService(
    IConversationRepository conversationRepository,
    IChatMessageRepository chatMessageRepository,
    ITeamRepository teamRepository,
    IPlayerRepository playerRepository,
    IMatchRepository matchRepository)
{
    /// <summary>Conversations involving any team the user plays on, newest activity first.</summary>
    public async Task<List<Conversation>> GetConversationsForUserAsync(Guid userId)
    {
        var conversations = await conversationRepository.GetForUserAsync(userId);
        return conversations
            .OrderByDescending(c => c.Messages.FirstOrDefault()?.SentAt ?? DateTime.MinValue)
            .ToList();
    }

    /// <summary>Maximum length of a chat message, shared by the REST endpoint and the hub.</summary>
    public const int MaxMessageLength = 1000;

    /// <summary>Validates message content. Returns an error message, or null when valid.</summary>
    public static string? ValidateContent(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return "Message cannot be empty";
        if (content.Length > MaxMessageLength)
            return $"Message cannot exceed {MaxMessageLength} characters";
        return null;
    }

    /// <summary>Admins, or players on either team of the conversation.</summary>
    public async Task<bool> CanAccessAsync(Guid userId, bool isAdmin, Conversation conversation)
    {
        if (isAdmin)
            return true;
        return await playerRepository.IsUserOnAnyTeamAsync(userId, conversation.TeamAId, conversation.TeamBId);
    }

    public async Task<Conversation?> GetConversationByIdAsync(Guid id)
    {
        return await conversationRepository.GetByIdAsync(id);
    }

    public async Task<Conversation?> GetConversationByTeamsAsync(Guid teamAId, Guid teamBId)
    {
        return await conversationRepository.GetByTeamsAsync(teamAId, teamBId);
    }

    public async Task<(Conversation? Conversation, string? Error)> CreateConversationAsync(
        Guid teamAId, Guid teamBId, Guid? matchId = null)
    {
        if (teamAId == teamBId)
            return (null, "A team cannot have a conversation with itself");

        var teamALeagueId = await teamRepository.GetLeagueIdAsync(teamAId);
        if (teamALeagueId == null)
            return (null, "Team A does not exist");
        var teamBLeagueId = await teamRepository.GetLeagueIdAsync(teamBId);
        if (teamBLeagueId == null)
            return (null, "Team B does not exist");

        var alreadyExists = await conversationRepository.ExistsAsync(teamAId, teamBId);
        if (alreadyExists)
            return (null, "A conversation already exists between these two teams");
        if (matchId.HasValue)
        {
            var match = await matchRepository.GetByIdAsync(matchId.Value);
            if (match == null)
                return (null, "The specified match does not exist");
            var teams = new[] { match.HomeTeamId, match.AwayTeamId };
            if (!teams.Contains(teamAId) || !teams.Contains(teamBId))
                return (null, "Both teams must play in the specified match");
        }

        var conversation = new Conversation { TeamAId = teamAId, TeamBId = teamBId, MatchId = matchId };
        var created = await conversationRepository.CreateAsync(conversation);
        return (created, null);
    }

    public async Task<List<ChatMessage>> GetMessagesAsync(Guid conversationId)
    {
        return await chatMessageRepository.GetByConversationIdAsync(conversationId);
    }

    /// <summary>
    /// Sends a message as <paramref name="senderPlayerId"/>. The player must belong to
    /// <paramref name="userId"/> (the authenticated caller), be a leader, and play on one of the two teams.
    /// </summary>
    public async Task<(ChatMessage? Message, ChatError Kind, string? Error)> SendMessageAsync(
        Guid conversationId, Guid userId, Guid senderPlayerId, string content)
    {
        var contentError = ValidateContent(content);
        if (contentError != null)
            return (null, ChatError.Invalid, contentError);

        var conversation = await conversationRepository.GetByIdAsync(conversationId);
        if (conversation == null)
            return (null, ChatError.NotFound, "The conversation does not exist");

        var player = await playerRepository.GetByIdAsync(senderPlayerId);
        if (player == null || player.UserId != userId)
            return (null, ChatError.Forbidden, "You cannot send messages as this player");

        if (!player.IsLeader)
            return (null, ChatError.Forbidden, "Only team leaders can send messages");

        if (player.TeamId != conversation.TeamAId && player.TeamId != conversation.TeamBId)
            return (null, ChatError.Forbidden, "Player does not belong to either team in the conversation");

        var message = new ChatMessage
        {
            ConversationId = conversationId,
            SenderPlayerId = senderPlayerId,
            Content = content.Trim(),
            SentAt = DateTime.UtcNow
        };

        var created = await chatMessageRepository.CreateAsync(message);
        created.SenderPlayer ??= player;
        return (created, ChatError.None, null);
    }
}