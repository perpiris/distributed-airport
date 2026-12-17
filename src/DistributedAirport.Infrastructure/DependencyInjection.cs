using DistributedAirport.Application.Abstractions.Persistence;
using DistributedAirport.Domain.Gates;
using DistributedAirport.Infrastructure.HealthChecks;
using DistributedAirport.Infrastructure.Persistence;
using DistributedAirport.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DistributedAirport.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("AirportDb")
            ?? throw new InvalidOperationException("The connection string 'AirportDb' is missing.");

        services.AddDbContext<AirportDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<AirportDbContext>());
        services.AddScoped<IGateRepository, GateRepository>();
        services.AddSingleton(TimeProvider.System);

        services.AddHealthChecks()
            .AddDbContextCheck<AirportDbContext>(name: "airport-database", tags: [HealthCheckTags.Ready]);

        return services;
    }
}
