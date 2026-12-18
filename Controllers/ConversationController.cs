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
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ConversationResponseDto>> GetConversation(Guid id)
    {
        var conversation = await conversationService.GetConversationByIdAsync(id);

        if (conversation == null)
            return NotFound();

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
        var messages = await conversationService.GetMessagesAsync(id);

        var result = messages.Select(m => m.ToDto()).ToList();

        return Ok(result);
    }

    [HttpPost("{id:guid}/messages")]
    public async Task<ActionResult<ChatMessageResponseDto>> SendMessage(
        Guid id, SendMessageDto dto)
    {
        var (message, error) = await conversationService
            .SendMessageAsync(id, dto.SenderPlayerId, dto.Content);

        if (error != null)
            return BadRequest(error);

        return Ok(message!.ToDto());
    }
}