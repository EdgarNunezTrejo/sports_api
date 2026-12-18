using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using sports_api.DTOs;
using sports_api.Services;

namespace sports_api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = "Player,Admin")]
public class ConversationController(ConversationService conversationService) : ControllerBase
{
    /// <summary>GET /api/v1/conversation — conversations of the authenticated user's teams.</summary>
    [HttpGet]
    public async Task<ActionResult<List<ConversationResponseDto>>> GetMyConversations()
    {
        var conversations = await conversationService.GetConversationsForUserAsync(CurrentUserId);
        return Ok(conversations.Select(c => c.ToDto()).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ConversationResponseDto>> GetConversation(Guid id)
    {
        var conversation = await conversationService.GetConversationByIdAsync(id);

        if (conversation == null)
            return NotFound();

        if (!await conversationService.CanAccessAsync(CurrentUserId, User.IsInRole("Admin"), conversation))
            return Forbid();

        return Ok(conversation.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<ConversationResponseDto>> CreateConversation(
        CreateConversationDto dto)
    {
        var (conversation, error) = await conversationService
            .CreateConversationAsync(dto.TeamAId, dto.TeamBId, dto.MatchId);

        if (error != null)
            return BadRequest(error);

        return CreatedAtAction(nameof(GetConversation), new { id = conversation!.Id },
            conversation.ToDto());
    }

    [HttpGet("{id:guid}/messages")]
    public async Task<ActionResult<List<ChatMessageResponseDto>>> GetMessages(Guid id)
    {
        var conversation = await conversationService.GetConversationByIdAsync(id);
        if (conversation == null)
            return NotFound();

        if (!await conversationService.CanAccessAsync(CurrentUserId, User.IsInRole("Admin"), conversation))
            return Forbid();

        var messages = await conversationService.GetMessagesAsync(id);

        var result = messages.Select(m => m.ToDto()).ToList();

        return Ok(result);
    }

    [HttpPost("{id:guid}/messages")]
    public async Task<ActionResult<ChatMessageResponseDto>> SendMessage(
        Guid id, SendMessageDto dto)
    {
        var (message, kind, error) = await conversationService
            .SendMessageAsync(id, CurrentUserId, dto.SenderPlayerId, dto.Content);

        return kind switch
        {
            ChatError.None => Ok(message!.ToDto()),
            ChatError.NotFound => NotFound(error),
            ChatError.Forbidden => StatusCode(StatusCodes.Status403Forbidden, error),
            _ => BadRequest(error)
        };
    }

    /// <summary>Id of the authenticated user, from the JWT "sub" claim.</summary>
    private Guid CurrentUserId
    {
        get
        {
            var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            return claim != null && Guid.TryParse(claim.Value, out var id) ? id : Guid.Empty;
        }
    }
}
