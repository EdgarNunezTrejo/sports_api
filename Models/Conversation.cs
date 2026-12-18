namespace sports_api.Models;

public class Conversation
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid TeamAId { get; set; }
    public Team? TeamA { get; set; }

    public Guid TeamBId { get; set; }
    public Team? TeamB { get; set; }

    /// <summary>Optional match this conversation is coordinating.</summary>
    public Guid? MatchId { get; set; }
    public Match? Match { get; set; }

    public List<ChatMessage> Messages { get; set; } = new();
}