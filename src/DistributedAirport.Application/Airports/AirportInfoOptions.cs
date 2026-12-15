using System.ComponentModel.DataAnnotations;

namespace DistributedAirport.Application.Airports;

/// <summary>
/// The airport that this API instance runs. Each container is one airport.
/// </summary>
public sealed class AirportInfoOptions
{
    public const string SectionName = "AirportInfo";

    [Required]
    public string Code { get; set; } = string.Empty;

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Timezone { get; set; } = string.Empty;
}
