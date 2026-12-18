using Microsoft.EntityFrameworkCore;
using sports_api.Data;
using sports_api.Interfaces;
using sports_api.Models;

namespace sports_api.Repositories;

public class PlayerRepository(AppDbContext context) : IPlayerRepository
{
    public async Task<List<Player>> GetAllAsync()
    {
        return await context.Players.ToListAsync();
    }

    public async Task<Player?> GetByIdAsync(Guid id)
    {
        return await context.Players.FindAsync(id);
    }

    public async Task<List<Player>> GetByTeamIdAsync(Guid teamId)
    {
        return await context.Players
            .AsNoTracking()
            .Include(p => p.Position)
            .Where(p => p.TeamId == teamId)
            .OrderByDescending(p => p.IsLeader).ThenBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<Player> CreateAsync(Player player)
    {
        context.Players.Add(player);
        await context.SaveChangesAsync();
        return player;
    }

    public async Task<bool> BelongsToTeamAsync(Guid playerId, Guid teamId)
    {
        return await context.Players
            .AnyAsync(p => p.Id == playerId && p.TeamId == teamId);
    }

    public async Task<bool> IsLeaderAsync(Guid playerId)
    {
        return await context.Players
            .AnyAsync(p => p.Id == playerId && p.IsLeader);
    }

    public async Task<bool> IsUserOnAnyTeamAsync(Guid userId, Guid teamAId, Guid teamBId)
    {
        return await context.Players
            .AnyAsync(p => p.UserId == userId && (p.TeamId == teamAId || p.TeamId == teamBId));
    }

    public async Task<bool> IsLeaderOfTeamAsync(Guid userId, Guid teamId)
    {
        return await context.Players
            .AnyAsync(p => p.UserId == userId && p.TeamId == teamId && p.IsLeader);
    }
}
