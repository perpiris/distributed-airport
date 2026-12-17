using DistributedAirport.Application.Airports;
using DistributedAirport.Application.Airports.GetAirportInfo;
using DistributedAirport.Application.Gates.CreateGate;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace DistributedAirport.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddOptions<AirportInfoOptions>()
            .BindConfiguration(AirportInfoOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddSingleton<IValidateOptions<AirportInfoOptions>, AirportInfoOptionsValidator>();

        services.AddScoped<GetAirportInfoHandler>();
        services.AddScoped<CreateGateHandler>();

        return services;
    }
}
