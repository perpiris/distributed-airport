namespace DistributedAirport.Domain.Gates;

public sealed class Gate
{
    public Guid Id { get; private set; }
    public GateCode Code { get; private set; } = null!;
    public GateStatus Status { get; private set; }

    private Gate()
    {
    }

    public static Gate Create(string concourse, int number)
    {
        Gate newGate = new()
        {
            Id =  Guid.CreateVersion7(),
            Code =  GateCode.Create(concourse, number),
            Status =  GateStatus.Open
        };

        return newGate;
    }
}
