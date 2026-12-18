using sports_api.DTOs;
using sports_api.Interfaces;

namespace sports_api.Services;

/// <summary>User profile operations.</summary>
public class UserService(IUserRepository userRepository)
{
    /// <summary>Returns the profile and team memberships of a user, or null if the user does not exist.</summary>
    public async Task<MeResponseDto?> GetMeAsync(Guid userId)
    {
        var user = await userRepository.GetByIdWithMembershipsAsync(userId);
        if (user == null)
            return null;

        return new MeResponseDto
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            LastName = user.LastName,
            AvatarUrl = user.AvatarUrl,
            Role = user.Role.ToString(),
            Memberships = user.Players.Select(p => new MembershipDto
            {
                PlayerId = p.Id,
                IsLeader = p.IsLeader,
                Status = p.Status.ToString(),
                PositionId = p.PositionId,
                PositionName = p.Position?.Name,
                TeamId = p.TeamId,
                TeamName = p.Team?.Name ?? string.Empty,
                TeamLogoUrl = p.Team?.LogoUrl ?? string.Empty,
                LeagueId = p.Team?.LeagueId ?? Guid.Empty,
                LeagueName = p.Team?.League?.Name ?? string.Empty,
                SportSlug = p.Team?.League?.Sport?.Slug ?? string.Empty,
            }).ToList(),
        };
    }
}
