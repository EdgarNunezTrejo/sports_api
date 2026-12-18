using Microsoft.EntityFrameworkCore;
using sports_api.Data;
using sports_api.Interfaces;
using sports_api.Models;

namespace sports_api.Repositories;

public class LeagueRepository(AppDbContext context) : ILeagueRepository
{
    public async Task<List<League>> GetAllAsync()
    {
        return await context.Leagues
            .AsNoTracking()
            .Include(l => l.Sport)
            .Include(l => l.Teams)
            .ToListAsync();
    }

    public async Task<League?> GetByIdAsync(Guid id)
    {
        return await context.Leagues
            .AsNoTracking()
            .Include(l => l.Sport)
            .Include(l => l.Teams)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<League> CreateAsync(League league)
    {
        context.Leagues.Add(league);
        await context.SaveChangesAsync();
        return league;
    }

    public async Task<bool> ExistsAsync(Guid leagueId)
    {
        return await context.Leagues.AnyAsync(l => l.Id == leagueId);
    }
}
