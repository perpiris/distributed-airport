using DistributedAirport.Domain.Gates;

namespace DistributedAirport.Domain.UnitTests.Gates;

public sealed class GateTests
{
    [Fact]
    public void Create_WithValidCode_ReturnsOpenGateWithThatCode()
    {
        Gate gate = Gate.Create("C", 7);

        Assert.Equal(GateCode.Create("C", 7), gate.Code);
        Assert.Equal(GateStatus.Open, gate.Status);
        Assert.NotEqual(Guid.Empty, gate.Id);
    }

    [Fact]
    public void Create_CalledTwice_GivesEachGateADifferentId()
    {
        Gate first = Gate.Create("A", 1);
        Gate second = Gate.Create("A", 1);

        Assert.NotEqual(first.Id, second.Id);
    }

    [Theory]
    [InlineData("a", 1)]
    [InlineData("A", 0)]
    public void Create_WithInvalidCode_ThrowsInvalidGateCodeException(string concourse, int number)
    {
        Assert.Throws<InvalidGateCodeException>(() => Gate.Create(concourse, number));
    }
}
