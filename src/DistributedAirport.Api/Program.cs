using System.Globalization;
using DistributedAirport.Api.Extensions;
using DistributedAirport.Api.Telemetry;
using DistributedAirport.Application;
using DistributedAirport.Infrastructure;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture)
    .CreateBootstrapLogger();

try
{
    WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

    builder.Services
        .AddApplication()
        .AddInfrastructure(builder.Configuration)
        .AddTelemetry(builder.Configuration);

    builder.AddApiServices();

    WebApplication app = builder.Build();

    await app.ApplyMigrationsInDevelopmentAsync();
    await app.SeedGatesInDevelopmentAsync();

    app.UseApiPipeline();

    app.Run();
    return 0;
}
catch (Exception exception) when (exception is not HostAbortedException)
{
    Log.Fatal(exception, "Airport API terminated unexpectedly");
    return 1; // A non-zero exit code tells Docker / the orchestrator the process crashed, so it restarts it.
}
finally
{
    Log.CloseAndFlush();
}
