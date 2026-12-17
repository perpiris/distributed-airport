using DistributedAirport.Domain.Exceptions;
using DistributedAirport.Domain.Gates;

namespace DistributedAirport.Application.Gates.CreateGate;

public sealed class GateAlreadyExistsException : DomainException
{
    public GateAlreadyExistsException(GateCode code)
        : base("GATE_ALREADY_EXISTS", ErrorType.Conflict, $"The gate {code.Concourse}{code.Number} already exists.")
    {
    }
}
