namespace DistributedAirport.Infrastructure.HealthChecks;

/// <summary>
/// Tags that put each health check in a group. The API maps one health endpoint for each group.
/// </summary>
public static class HealthCheckTags
{
    /// <summary>
    /// Checks of the dependencies that the API needs to serve requests, for example the airport database.
    /// </summary>
    public const string Ready = "ready";
}
