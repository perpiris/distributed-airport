namespace DistributedAirport.Application.Airports.GetAirportInfo;

public sealed record AirportInfo(
    string AirportCode,
    string AirportName,
    string Timezone,
    DateTimeOffset CurrentTime);
