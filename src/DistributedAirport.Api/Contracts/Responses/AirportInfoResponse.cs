using DistributedAirport.Application.Airports.GetAirportInfo;

namespace DistributedAirport.Api.Contracts.Responses;

public sealed record AirportInfoResponse(
    string AirportCode,
    string AirportName,
    string Timezone,
    DateTimeOffset CurrentTime);

internal static class AirportInfoResponseExtensions
{
    public static AirportInfoResponse ToResponse(this AirportInfo airportInfo)
    {
        return new AirportInfoResponse(
            airportInfo.AirportCode,
            airportInfo.AirportName,
            airportInfo.Timezone,
            airportInfo.CurrentTime);
    }
}
