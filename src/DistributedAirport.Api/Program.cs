using System.Globalization;
using DistributedAirport.Api.ExceptionHandling;
using DistributedAirport.Api.HealthChecks;
using DistributedAirport.Api.Telemetry;
using DistributedAirport.Application;
using DistributedAirport.Application.Airports;
using DistributedAirport.Infrastructure;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.SystemConsole.Themes;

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

    builder.Services.AddSerilog((services, configuration) => configuration
        .Enrich.WithProperty("Application", services.GetRequiredService<IOptions<AirportInfoOptions>>().Value.Code)
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture, theme: AnsiConsoleTheme.Code)
        .WriteToOpenTelemetry(services, builder.Configuration));

    builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = ProblemDetailsCustomizer.Customize);
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

    builder.Services.AddControllers();
    builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, context, _) =>
    {
        string airportCode = context.ApplicationServices.GetRequiredService<IOptions<AirportInfoOptions>>().Value.Code;
        document.Info.Title = $"{airportCode} Airport API";
        return Task.CompletedTask;
    }));

    WebApplication app = builder.Build();

    string airportCode = app.Services.GetRequiredService<IOptions<AirportInfoOptions>>().Value.Code;

    app.UseSerilogRequestLogging(options => options.GetLevel = (httpContext, _, exception) =>
        HealthCheckEndpoints.IsHealthCheckRequest(httpContext) ? LogEventLevel.Verbose
        : exception is not null || httpContext.Response.StatusCode >= StatusCodes.Status500InternalServerError ? LogEventLevel.Error
        : LogEventLevel.Information);
    app.UseExceptionHandler();
    app.UseStatusCodePages();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.UseSwaggerUI(options =>
        {
            options.DocumentTitle = $"{airportCode} Airport API";
            options.SwaggerEndpoint("/openapi/v1.json", $"{airportCode} Airport API v1");
        });
    }

    app.UseAuthorization();
    app.MapControllers();
    app.MapHealthCheckEndpoints();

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
