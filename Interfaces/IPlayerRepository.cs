using sports_api.Models;

namespace sports_api.Interfaces;

public interface IPlayerRepository
{
    Task<List<Player>> GetAllAsync();
    Task<Player?> GetByIdAsync(Guid id);
    Task<List<Player>> GetByTeamIdAsync(Guid teamId);
    Task<bool> BelongsToTeamAsync(Guid playerId, Guid teamId);
    Task<bool> IsLeaderAsync(Guid playerId);
    Task<Player> CreateAsync(Player player);
    Task<bool> IsLeaderOfTeamAsync(Guid userId, Guid teamId);
    Task<bool> IsUserOnAnyTeamAsync(Guid userId, Guid teamAId, Guid teamBId);
}