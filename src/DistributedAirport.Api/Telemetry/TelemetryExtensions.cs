using DistributedAirport.Api.HealthChecks;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;

namespace DistributedAirport.Api.Telemetry;

/// <summary>
/// Sets up OpenTelemetry traces and metrics with the OpenTelemetry SDK, and logs with the Serilog OpenTelemetry sink.
/// The OTLP export is on only when OTEL_EXPORTER_OTLP_ENDPOINT is set, so a local run with no collector sends nothing.
/// </summary>
internal static class TelemetryExtensions
{
    private const string OtlpEndpointKey = "OTEL_EXPORTER_OTLP_ENDPOINT";
    private const string RuntimeMeterName = "System.Runtime";

    public static IServiceCollection AddTelemetry(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<AirportResourceDetector>();

        OpenTelemetryBuilder openTelemetry = services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddDetector(provider => provider.GetRequiredService<AirportResourceDetector>()))
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation(options => options.Filter = httpContext => !HealthCheckEndpoints.IsHealthCheckRequest(httpContext))
                .AddSqlClientInstrumentation())
            .WithMetrics(metrics => metrics
                .AddAspNetCoreInstrumentation()
                .AddMeter(RuntimeMeterName));

        if (IsOtlpExporterEnabled(configuration))
        {
            openTelemetry.UseOtlpExporter();
        }

        return services;
    }

    /// <summary>
    /// Sends Serilog events as OpenTelemetry log records, with the same resource as the traces and metrics.
    /// Each record keeps its properties as attributes and gets the trace ID and span ID of the current activity.
    /// </summary>
    public static LoggerConfiguration WriteToOpenTelemetry(
        this LoggerConfiguration loggerConfiguration,
        IServiceProvider services,
        IConfiguration configuration)
    {
        if (!IsOtlpExporterEnabled(configuration))
        {
            return loggerConfiguration;
        }

        Resource resource = services.GetRequiredService<AirportResourceDetector>().Detect();

        return loggerConfiguration.WriteTo.OpenTelemetry(options =>
        {
            options.Endpoint = configuration[OtlpEndpointKey];
            options.ResourceAttributes = resource.Attributes.ToDictionary(attribute => attribute.Key, attribute => attribute.Value);
        });
    }

    private static bool IsOtlpExporterEnabled(IConfiguration configuration)
    {
        return !string.IsNullOrWhiteSpace(configuration[OtlpEndpointKey]);
    }
}
