using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using sports_api.DTOs;
using sports_api.Services;

namespace sports_api.Controllers;

/// <summary>Endpoints about the authenticated user.</summary>
[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = "Player,Admin")]
public class UserController(UserService userService) : ControllerBase
{
    /// <summary>GET /api/v1/user/me — profile + team memberships (player ids needed for chat).</summary>
    [HttpGet("me")]
    public async Task<ActionResult<MeResponseDto>> GetMe()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
        if (claim == null || !Guid.TryParse(claim.Value, out var userId))
            return Unauthorized();

        var me = await userService.GetMeAsync(userId);
        if (me == null)
            return NotFound();

        return Ok(me);
    }
}
