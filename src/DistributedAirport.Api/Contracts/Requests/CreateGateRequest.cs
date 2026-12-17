using DistributedAirport.Application.Gates.CreateGate;

namespace DistributedAirport.Api.Contracts.Requests;

public sealed record CreateGateRequest(string Concourse, int Number);

internal static class CreateGateRequestExtensions
{
    public static CreateGateCommand ToCommand(this CreateGateRequest request)
    {
        return new CreateGateCommand(request.Concourse, request.Number);
    }
}
