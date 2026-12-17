namespace DistributedAirport.Domain.Gates;

public interface IGateRepository
{
    Task<bool> ExistsAsync(GateCode code, CancellationToken cancellationToken);

    void Add(Gate gate);
}
