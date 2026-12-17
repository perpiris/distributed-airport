using DistributedAirport.Api.HealthChecks;
using DistributedAirport.Application.Airports;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Events;

namespace DistributedAirport.Api.Extensions;

internal static class ApiPipeline
{
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        UseRequestLogging(app);
        UseErrorHandling(app);

        if (app.Environment.IsDevelopment())
        {
            UseAirportOpenApi(app);
        }

        app.UseAuthorization();
        MapEndpoints(app);

        return app;
    }

    private static void UseRequestLogging(WebApplication app)
    {
        app.UseSerilogRequestLogging(options => options.GetLevel = GetRequestLogLevel);
    }

    private static void UseErrorHandling(WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseStatusCodePages();
    }

    private static void UseAirportOpenApi(WebApplication app)
    {
        string airportCode = app.Services.GetRequiredService<IOptions<AirportInfoOptions>>().Value.Code;

        app.MapOpenApi();
        app.UseSwaggerUI(options =>
        {
            options.DocumentTitle = $"{airportCode} Airport API";
            options.SwaggerEndpoint("/openapi/v1.json", $"{airportCode} Airport API v1");
        });
    }

    private static void MapEndpoints(WebApplication app)
    {
        app.MapControllers();
        app.MapHealthCheckEndpoints();
    }

    private static LogEventLevel GetRequestLogLevel(HttpContext httpContext, double elapsedMilliseconds, Exception? exception)
    {
        if (HealthCheckEndpoints.IsHealthCheckRequest(httpContext))
        {
            return LogEventLevel.Verbose;
        }

        return exception is not null || httpContext.Response.StatusCode >= StatusCodes.Status500InternalServerError
            ? LogEventLevel.Error
            : LogEventLevel.Information;
    }
}
