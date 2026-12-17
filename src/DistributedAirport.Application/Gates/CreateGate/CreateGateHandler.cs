using DistributedAirport.Application.Abstractions.Persistence;
using DistributedAirport.Domain.Gates;

namespace DistributedAirport.Application.Gates.CreateGate;

public sealed class CreateGateHandler
{
    private readonly IGateRepository _gateRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateGateHandler(IGateRepository gateRepository, IUnitOfWork unitOfWork)
    {
        _gateRepository = gateRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreatedGate> HandleAsync(CreateGateCommand command, CancellationToken cancellationToken)
    {
        Gate gate = Gate.Create(command.Concourse, command.Number);

        if (await _gateRepository.ExistsAsync(gate.Code, cancellationToken))
        {
            throw new GateAlreadyExistsException(gate.Code);
        }

        _gateRepository.Add(gate);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreatedGate(gate.Id, gate.Code.Concourse, gate.Code.Number, gate.Status);
    }
}
