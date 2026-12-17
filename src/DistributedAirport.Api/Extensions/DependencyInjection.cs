using System.Globalization;
using DistributedAirport.Api.ExceptionHandling;
using DistributedAirport.Api.Telemetry;
using DistributedAirport.Application.Airports;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

namespace DistributedAirport.Api.Extensions;

internal static class DependencyInjection
{
    public static WebApplicationBuilder AddApiServices(this WebApplicationBuilder builder)
    {
        AddSerilogLogging(builder);
        AddErrorHandling(builder.Services);
        builder.Services.AddControllers();
        AddAirportOpenApi(builder.Services);

        return builder;
    }

    private static void AddSerilogLogging(WebApplicationBuilder builder)
    {
        builder.Services.AddSerilog((services, configuration) => configuration
            .Enrich.WithProperty("Application", services.GetRequiredService<IOptions<AirportInfoOptions>>().Value.Code)
            .ReadFrom.Configuration(builder.Configuration)
            .ReadFrom.Services(services)
            .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture, theme: AnsiConsoleTheme.Code)
            .WriteToOpenTelemetry(services, builder.Configuration));
    }

    private static void AddErrorHandling(IServiceCollection services)
    {
        services.AddProblemDetails(options => options.CustomizeProblemDetails = ProblemDetailsCustomizer.Customize);
        services.AddExceptionHandler<GlobalExceptionHandler>();
    }

    private static void AddAirportOpenApi(IServiceCollection services)
    {
        services.AddOpenApi(options => options.AddDocumentTransformer((document, context, _) =>
        {
            string airportCode = context.ApplicationServices.GetRequiredService<IOptions<AirportInfoOptions>>().Value.Code;
            document.Info.Title = $"{airportCode} Airport API";
            return Task.CompletedTask;
        }));
    }
}
