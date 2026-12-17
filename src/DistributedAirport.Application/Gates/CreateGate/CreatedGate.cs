using DistributedAirport.Domain.Gates;

namespace DistributedAirport.Application.Gates.CreateGate;

public sealed record CreatedGate(
    Guid Id,
    string Concourse,
    int Number,
    GateStatus Status);
