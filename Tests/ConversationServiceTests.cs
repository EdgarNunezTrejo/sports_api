using Moq;
using sports_api.Interfaces;
using sports_api.Models;
using sports_api.Services;
using Xunit;

namespace Tests;

public class ConversationServiceTests
{
    private readonly Mock<IConversationRepository> _conversationRepoMock = new();
    private readonly Mock<IChatMessageRepository> _messageRepoMock = new();
    private readonly Mock<ITeamRepository> _teamRepoMock = new();
    private readonly Mock<IPlayerRepository> _playerRepoMock = new();
    private readonly Mock<IMatchRepository> _matchRepoMock = new();
    private readonly ConversationService _sut;

    private readonly Guid _userId = Guid.NewGuid();
    private readonly Conversation _conversation = new() { TeamAId = Guid.NewGuid(), TeamBId = Guid.NewGuid() };

    public ConversationServiceTests()
    {
        _sut = new ConversationService(_conversationRepoMock.Object, _messageRepoMock.Object,
            _teamRepoMock.Object, _playerRepoMock.Object, _matchRepoMock.Object);
        _conversationRepoMock.Setup(r => r.GetByIdAsync(_conversation.Id)).ReturnsAsync(_conversation);
        _messageRepoMock.Setup(r => r.CreateAsync(It.IsAny<ChatMessage>())).ReturnsAsync((ChatMessage m) => m);
    }

    private Player LeaderOfTeamA(Guid? userId = null) =>
        new() { UserId = userId ?? _userId, TeamId = _conversation.TeamAId, IsLeader = true };

    [Fact]
    public async Task SendMessageAsync_WhenPlayerBelongsToAnotherUser_IsForbidden()
    {
        var someoneElsesPlayer = LeaderOfTeamA(userId: Guid.NewGuid());
        _playerRepoMock.Setup(r => r.GetByIdAsync(someoneElsesPlayer.Id)).ReturnsAsync(someoneElsesPlayer);

        var (message, kind, error) = await _sut.SendMessageAsync(_conversation.Id, _userId, someoneElsesPlayer.Id, "hi");

        Assert.Null(message);
        Assert.Equal(ChatError.Forbidden, kind);
        Assert.Equal("You cannot send messages as this player", error);
        _messageRepoMock.Verify(r => r.CreateAsync(It.IsAny<ChatMessage>()), Times.Never);
    }

    [Fact]
    public async Task SendMessageAsync_WhenPlayerIsNotLeader_IsForbidden()
    {
        var player = LeaderOfTeamA();
        player.IsLeader = false;
        _playerRepoMock.Setup(r => r.GetByIdAsync(player.Id)).ReturnsAsync(player);

        var (_, kind, _) = await _sut.SendMessageAsync(_conversation.Id, _userId, player.Id, "hi");

        Assert.Equal(ChatError.Forbidden, kind);
    }

    [Fact]
    public async Task SendMessageAsync_WhenPlayerIsOnAnotherTeam_IsForbidden()
    {
        var player = LeaderOfTeamA();
        player.TeamId = Guid.NewGuid();
        _playerRepoMock.Setup(r => r.GetByIdAsync(player.Id)).ReturnsAsync(player);

        var (_, kind, _) = await _sut.SendMessageAsync(_conversation.Id, _userId, player.Id, "hi");

        Assert.Equal(ChatError.Forbidden, kind);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SendMessageAsync_WhenContentIsBlank_IsInvalid(string content)
    {
        var (_, kind, error) = await _sut.SendMessageAsync(_conversation.Id, _userId, Guid.NewGuid(), content);

        Assert.Equal(ChatError.Invalid, kind);
        Assert.Equal("Message cannot be empty", error);
    }

    [Fact]
    public async Task SendMessageAsync_WhenContentTooLong_IsInvalid()
    {
        var content = new string('a', ConversationService.MaxMessageLength + 1);

        var (_, kind, _) = await _sut.SendMessageAsync(_conversation.Id, _userId, Guid.NewGuid(), content);

        Assert.Equal(ChatError.Invalid, kind);
    }

    [Fact]
    public async Task SendMessageAsync_WhenConversationMissing_IsNotFound()
    {
        var (_, kind, _) = await _sut.SendMessageAsync(Guid.NewGuid(), _userId, Guid.NewGuid(), "hi");

        Assert.Equal(ChatError.NotFound, kind);
    }

    [Fact]
    public async Task SendMessageAsync_WhenOwnLeaderPlayer_CreatesTrimmedMessage()
    {
        var player = LeaderOfTeamA();
        _playerRepoMock.Setup(r => r.GetByIdAsync(player.Id)).ReturnsAsync(player);

        var (message, kind, error) = await _sut.SendMessageAsync(_conversation.Id, _userId, player.Id, "  See you at 18:30  ");

        Assert.Equal(ChatError.None, kind);
        Assert.Null(error);
        Assert.Equal("See you at 18:30", message!.Content);
        Assert.Equal(player.Id, message.SenderPlayerId);
    }

    [Fact]
    public async Task CanAccessAsync_WhenUserNotOnEitherTeam_ReturnsFalse()
    {
        _playerRepoMock.Setup(r => r.IsUserOnAnyTeamAsync(_userId, _conversation.TeamAId, _conversation.TeamBId)).ReturnsAsync(false);

        Assert.False(await _sut.CanAccessAsync(_userId, isAdmin: false, _conversation));
    }

    [Fact]
    public async Task CanAccessAsync_WhenUserOnATeam_ReturnsTrue()
    {
        _playerRepoMock.Setup(r => r.IsUserOnAnyTeamAsync(_userId, _conversation.TeamAId, _conversation.TeamBId)).ReturnsAsync(true);

        Assert.True(await _sut.CanAccessAsync(_userId, isAdmin: false, _conversation));
    }

    [Fact]
    public async Task CanAccessAsync_WhenAdmin_ReturnsTrueWithoutLookup()
    {
        Assert.True(await _sut.CanAccessAsync(_userId, isAdmin: true, _conversation));
        _playerRepoMock.Verify(r => r.IsUserOnAnyTeamAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>()), Times.Never);
    }
}
