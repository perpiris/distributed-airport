using Microsoft.Extensions.Options;

namespace DistributedAirport.Application.Airports.GetAirportInfo;

public sealed class GetAirportInfoHandler
{
    private readonly AirportInfoOptions _airportInfo;
    private readonly TimeProvider _timeProvider;

    public GetAirportInfoHandler(IOptions<AirportInfoOptions> options, TimeProvider timeProvider)
    {
        _airportInfo = options.Value;
        _timeProvider = timeProvider;
    }

    public AirportInfo Handle()
    {
        TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(_airportInfo.Timezone);
        DateTimeOffset currentTime = TimeZoneInfo.ConvertTime(_timeProvider.GetUtcNow(), timeZone);

        return new AirportInfo(_airportInfo.Code, _airportInfo.Name, _airportInfo.Timezone, currentTime);
    }
}
