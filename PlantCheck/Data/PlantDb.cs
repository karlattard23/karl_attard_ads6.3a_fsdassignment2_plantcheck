using Microsoft.EntityFrameworkCore;
using PlantCheck.Models;

namespace PlantCheck.Data;
public class PlantDb(DbContextOptions<PlantDb> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<PlantResult> Results => Set<PlantResult>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<PlantResult>().HasOne<Member>().WithMany().HasForeignKey(x => x.Owner);
        builder.Entity<PlantResult>().HasIndex(x => new { x.Owner, x.CreatedUtc });
    }
}
