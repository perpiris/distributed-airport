using DistributedAirport.Application.Abstractions.Persistence;
using DistributedAirport.Domain.Gates;
using Microsoft.EntityFrameworkCore;

namespace DistributedAirport.Infrastructure.Persistence;

public sealed class AirportDbContext : DbContext, IUnitOfWork
{
    public AirportDbContext(DbContextOptions<AirportDbContext> options) : base(options)
    {
    }

    public DbSet<Gate> Gates => Set<Gate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AirportDbContext).Assembly);
    }
}
