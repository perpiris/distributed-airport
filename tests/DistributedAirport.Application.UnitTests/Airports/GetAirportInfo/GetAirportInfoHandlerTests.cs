using DistributedAirport.Application.Airports;
using DistributedAirport.Application.Airports.GetAirportInfo;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace DistributedAirport.Application.UnitTests.Airports.GetAirportInfo;

public sealed class GetAirportInfoHandlerTests
{
    private static readonly AirportInfoOptions AthensOptions = new()
    {
        Code = "ATH",
        Name = "Athens International Airport",
        Timezone = "Europe/Athens"
    };

    [Fact]
    public void Handle_ReturnsConfiguredAirport()
    {
        GetAirportInfoHandler handler = CreateHandler(new FakeTimeProvider());

        AirportInfo airportInfo = handler.Handle();

        Assert.Equal("ATH", airportInfo.AirportCode);
        Assert.Equal("Athens International Airport", airportInfo.AirportName);
        Assert.Equal("Europe/Athens", airportInfo.Timezone);
    }

    // Athens uses UTC+2 in winter and UTC+3 in summer (daylight saving time).
    [Theory]
    [InlineData(1, 2)]
    [InlineData(7, 3)]
    public void Handle_ReturnsCurrentTimeInAirportTimezone(int month, int expectedOffsetHours)
    {
        DateTimeOffset utcNow = new(2026, month, 15, 12, 0, 0, TimeSpan.Zero);
        GetAirportInfoHandler handler = CreateHandler(new FakeTimeProvider(utcNow));

        AirportInfo airportInfo = handler.Handle();

        Assert.Equal(TimeSpan.FromHours(expectedOffsetHours), airportInfo.CurrentTime.Offset);
        Assert.Equal(utcNow, airportInfo.CurrentTime);
    }

    private static GetAirportInfoHandler CreateHandler(TimeProvider timeProvider)
    {
        return new GetAirportInfoHandler(Options.Create(AthensOptions), timeProvider);
    }
}
