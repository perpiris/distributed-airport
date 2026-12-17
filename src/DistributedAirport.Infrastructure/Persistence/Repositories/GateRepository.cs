using DistributedAirport.Domain.Gates;
using Microsoft.EntityFrameworkCore;

namespace DistributedAirport.Infrastructure.Persistence.Repositories;

internal sealed class GateRepository : IGateRepository
{
    private readonly AirportDbContext _dbContext;

    public GateRepository(AirportDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> ExistsAsync(GateCode code, CancellationToken cancellationToken)
    {
        return _dbContext.Gates.AnyAsync(
            gate => gate.Code.Concourse == code.Concourse && gate.Code.Number == code.Number,
            cancellationToken);
    }

    public void Add(Gate gate)
    {
        _dbContext.Gates.Add(gate);
    }
}
