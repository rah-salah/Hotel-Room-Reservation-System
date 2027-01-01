using HRRS.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRRS.Infrastructure.Data;

public class HrrsDbContext(DbContextOptions<HrrsDbContext> options)
    : DbContext(options)
{
    public DbSet<Person> People => Set<Person>();
    public DbSet<Guest> Guests => Set<Guest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(HrrsDbContext).Assembly);
    }
}
