using DistributedAirport.Domain.Exceptions;

namespace DistributedAirport.Domain.Gates;

public sealed class InvalidGateCodeException : DomainException
{
    public InvalidGateCodeException(string message)
        : base("INVALID_GATE_CODE", ErrorType.Validation, message)
    {
    }
}
