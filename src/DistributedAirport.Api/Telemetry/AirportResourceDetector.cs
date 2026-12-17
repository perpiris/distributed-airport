using System.Reflection;
using DistributedAirport.Application.Airports;
using Microsoft.Extensions.Options;
using OpenTelemetry.Resources;

namespace DistributedAirport.Api.Telemetry;

/// <summary>
/// Gives the OpenTelemetry resource that identifies this API instance. Traces, metrics and logs all use
/// this one instance, so they share the same service instance ID and the backend shows them together.
/// Each airport is its own service, for example "ath-airport-api", so the service map shows the calls
/// between airports. Register it as a singleton: the instance ID is made one time, in the constructor.
/// </summary>
internal sealed class AirportResourceDetector : IResourceDetector
{
    private const string AirportCodeAttribute = "airport.code";
    private const string DeploymentEnvironmentAttribute = "deployment.environment.name";
    private const string ServiceNameSuffix = "-airport-api";

    private readonly Resource _resource;

    public AirportResourceDetector(IOptions<AirportInfoOptions> options, IHostEnvironment environment)
    {
        string airportCode = options.Value.Code;
        string? serviceVersion = typeof(AirportResourceDetector).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

        _resource = ResourceBuilder.CreateEmpty()
            .AddService(serviceName: airportCode.ToLowerInvariant() + ServiceNameSuffix, serviceVersion: serviceVersion)
            .AddAttributes(new Dictionary<string, object>
            {
                [AirportCodeAttribute] = airportCode,
                [DeploymentEnvironmentAttribute] = environment.EnvironmentName
            })
            .Build();
    }

    public Resource Detect()
    {
        return _resource;
    }
}
