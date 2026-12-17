namespace DistributedAirport.Domain.Gates;

public sealed record GateCode
{
    public string Concourse { get; }
    public int Number { get; }

    private GateCode(string concourse, int number)
    {
        Concourse = concourse;
        Number = number;
    }

    public static GateCode Create(string concourse, int number)
    {
        if (concourse is not { Length: 1 } || !char.IsAsciiLetterUpper(concourse[0]))
        {
            throw new InvalidGateCodeException($"The concourse '{concourse}' is not valid. Use 1 letter from A to Z.");
        }

        if (number < 1)
        {
            throw new InvalidGateCodeException($"The gate number {number} is not valid. Use a number of 1 or more.");
        }

        return new GateCode(concourse, number);
    }
}
