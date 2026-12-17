using DistributedAirport.Domain.Exceptions;
using DistributedAirport.Domain.Gates;

namespace DistributedAirport.Domain.UnitTests.Gates;

public sealed class GateCodeTests
{
    [Theory]
    [InlineData("A", 1)]
    [InlineData("Z", 999)]
    public void Create_WithValidValues_ReturnsCodeWithThoseValues(string concourse, int number)
    {
        GateCode code = GateCode.Create(concourse, number);

        Assert.Equal(concourse, code.Concourse);
        Assert.Equal(number, code.Number);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("a")]
    [InlineData("1")]
    [InlineData("AB")]
    [InlineData("Α")]
    public void Create_WithInvalidConcourse_ThrowsValidationError(string? concourse)
    {
        InvalidGateCodeException exception = Assert.Throws<InvalidGateCodeException>(
            () => GateCode.Create(concourse!, 1));

        Assert.Equal("INVALID_GATE_CODE", exception.ErrorCode);
        Assert.Equal(ErrorType.Validation, exception.ErrorType);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Create_WithNumberBelowOne_ThrowsValidationError(int number)
    {
        InvalidGateCodeException exception = Assert.Throws<InvalidGateCodeException>(
            () => GateCode.Create("A", number));

        Assert.Equal("INVALID_GATE_CODE", exception.ErrorCode);
        Assert.Equal(ErrorType.Validation, exception.ErrorType);
    }

    [Fact]
    public void Equals_WithSameValues_ReturnsTrue()
    {
        Assert.Equal(GateCode.Create("B", 12), GateCode.Create("B", 12));
    }

    [Theory]
    [InlineData("A", 12)]
    [InlineData("B", 13)]
    public void Equals_WithDifferentValues_ReturnsFalse(string concourse, int number)
    {
        Assert.NotEqual(GateCode.Create("B", 12), GateCode.Create(concourse, number));
    }
}
