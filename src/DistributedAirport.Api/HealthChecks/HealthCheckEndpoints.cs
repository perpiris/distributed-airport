using DistributedAirport.Infrastructure.HealthChecks;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace DistributedAirport.Api.HealthChecks;

/// <summary>
/// Maps the health endpoints:
/// <list type="bullet">
/// <item>/health/live runs no checks. It tells that the process is up and answers requests.</item>
/// <item>/health/ready runs the checks with the "ready" tag, for example the database check. It tells that the API can serve requests.</item>
/// </list>
/// Each endpoint returns 200 when healthy and 503 when unhealthy.
/// </summary>
internal static class HealthCheckEndpoints
{
    private const string BasePath = "/health";
    private const string LivePath = BasePath + "/live";
    private const string ReadyPath = BasePath + "/ready";

    public static WebApplication MapHealthCheckEndpoints(this WebApplication app)
    {
        app.MapHealthChecks(LivePath, new HealthCheckOptions
        {
            Predicate = _ => false
        });

        app.MapHealthChecks(ReadyPath, new HealthCheckOptions
        {
            Predicate = healthCheck => healthCheck.Tags.Contains(HealthCheckTags.Ready)
        });

        return app;
    }

    /// <summary>
    /// Tells if the request is for a health endpoint. Docker calls these endpoints every few seconds,
    /// so the request log and the traces leave them out.
    /// </summary>
    public static bool IsHealthCheckRequest(HttpContext httpContext)
    {
        return httpContext.Request.Path.StartsWithSegments(BasePath, StringComparison.OrdinalIgnoreCase);
    }
}
