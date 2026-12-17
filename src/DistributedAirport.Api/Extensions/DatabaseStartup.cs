using DistributedAirport.Domain.Gates;
using DistributedAirport.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DistributedAirport.Api.Extensions;

internal static class DatabaseStartup
{
    private static readonly string[] SeedConcourses = ["A", "B"];
    private const int SeedGatesPerConcourse = 20;

    // Development only: a fresh `docker compose up` gets a working database with no manual step.
    // Production never migrates at startup: several instances of one airport would race, and the
    // database user of the API must not have DDL rights. There, the pipeline applies the migrations
    // before the deployment.
    public static async Task ApplyMigrationsInDevelopmentAsync(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        // The DbContext is scoped and there is no request yet, so a scope is created for it.
        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
        AirportDbContext dbContext = scope.ServiceProvider.GetRequiredService<AirportDbContext>();

        await dbContext.Database.MigrateAsync(app.Lifetime.ApplicationStopping);
    }

    // Development only: adds the gates A1 to A20 and B1 to B20 to an empty database. If the database
    // has any gates, it does nothing, so a restart does not add them again.
    // Call it after ApplyMigrationsInDevelopmentAsync, so the Gates table exists.
    public static async Task SeedGatesInDevelopmentAsync(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        CancellationToken cancellationToken = app.Lifetime.ApplicationStopping;

        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
        AirportDbContext dbContext = scope.ServiceProvider.GetRequiredService<AirportDbContext>();

        if (await dbContext.Gates.AnyAsync(cancellationToken))
        {
            return;
        }

        foreach (string concourse in SeedConcourses)
        {
            for (int number = 1; number <= SeedGatesPerConcourse; number++)
            {
                dbContext.Gates.Add(Gate.Create(concourse, number));
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
