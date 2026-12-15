using Microsoft.EntityFrameworkCore;

namespace DistributedAirport.Infrastructure.Persistence;

public sealed class AirportDbContext : DbContext
{
    public AirportDbContext(DbContextOptions<AirportDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AirportDbContext).Assembly);
    }
}
