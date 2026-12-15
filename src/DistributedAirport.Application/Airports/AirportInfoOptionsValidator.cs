using Microsoft.Extensions.Options;

namespace DistributedAirport.Application.Airports;

/// <summary>
/// Checks that <see cref="AirportInfoOptions.Timezone"/> is a time zone that the system knows.
/// With ValidateOnStart, a bad value stops the app at startup instead of failing every request.
/// </summary>
internal sealed class AirportInfoOptionsValidator : IValidateOptions<AirportInfoOptions>
{
    public ValidateOptionsResult Validate(string? name, AirportInfoOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.Timezone))
        {
            return ValidateOptionsResult.Skip;
        }

        return TimeZoneInfo.TryFindSystemTimeZoneById(options.Timezone, out _)
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail($"'{options.Timezone}' is not a known time zone ID.");
    }
}
