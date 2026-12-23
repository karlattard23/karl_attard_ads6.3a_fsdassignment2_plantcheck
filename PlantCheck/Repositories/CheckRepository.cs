using Microsoft.EntityFrameworkCore;
using PlantCheck.Data;
using PlantCheck.Models;

namespace PlantCheck.Repositories;
public interface ICheckRepository
{
    Task<List<PlantResult>> History(string owner);
    Task<PlantResult?> Find(string owner, int id);
    Task Save(PlantResult result);
}
public class CheckRepository(PlantDb db) : ICheckRepository
{
    public Task<List<PlantResult>> History(string owner) => db.Results.AsNoTracking()
        .Where(x => x.Owner == owner).OrderByDescending(x => x.CreatedUtc).ToListAsync();
    public Task<PlantResult?> Find(string owner, int id) => db.Results.AsNoTracking()
        .SingleOrDefaultAsync(x => x.Owner == owner && x.Id == id);
    public async Task Save(PlantResult result)
    {
        db.Results.Add(result);
        await db.SaveChangesAsync();
    }
}
