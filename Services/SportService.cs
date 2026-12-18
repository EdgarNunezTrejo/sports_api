using sports_api.Models;
using sports_api.Interfaces;

namespace sports_api.Services;

public class SportService(ISportRepository repository)
{
    public async Task<List<Sport>> GetAllSportsAsync()
    {
        return await repository.GetAllAsync();
    }

    public async Task<Sport?> GetSportByIdAsync(Guid id)
    {
        return await repository.GetByIdAsync(id);
    }

    public async Task<Sport> CreateSportAsync(string name, string slug = "")
    {
        var sport = new Sport
        {
            Name = name,
            Slug = string.IsNullOrWhiteSpace(slug)
                ? name.Trim().ToLowerInvariant().Replace(' ', '-')
                : slug.Trim().ToLowerInvariant()
        };
        return await repository.CreateAsync(sport);
    }
}
