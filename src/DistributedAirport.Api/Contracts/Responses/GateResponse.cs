using DistributedAirport.Application.Gates.CreateGate;

namespace DistributedAirport.Api.Contracts.Responses;

public sealed record GateResponse(
    Guid Id,
    string Concourse,
    int Number,
    string Status);

internal static class GateResponseExtensions
{
    public static GateResponse ToResponse(this CreatedGate gate)
    {
        return new GateResponse(gate.Id, gate.Concourse, gate.Number, gate.Status.ToString());
    }
}
