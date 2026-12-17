using DistributedAirport.Application.Abstractions.Persistence;
using DistributedAirport.Application.Gates.CreateGate;
using DistributedAirport.Domain.Gates;

namespace DistributedAirport.Application.UnitTests.Gates.CreateGate;

public sealed class CreateGateHandlerTests
{
    private readonly IGateRepository _gateRepository = Substitute.For<IGateRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly CreateGateHandler _handler;

    public CreateGateHandlerTests()
    {
        _handler = new CreateGateHandler(_gateRepository, _unitOfWork);
    }

    [Fact]
    public async Task HandleAsync_WithNewGateCode_AddsOpenGateAndSavesIt()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        _gateRepository.ExistsAsync(GateCode.Create("C", 7), cancellationToken).Returns(false);

        Gate? added = null;
        _gateRepository.Add(Arg.Do<Gate>(gate => added = gate));

        CreatedGate result = await _handler.HandleAsync(new CreateGateCommand("C", 7), cancellationToken);

        Assert.NotNull(added);
        Assert.Equal(GateCode.Create("C", 7), added.Code);
        Assert.Equal(GateStatus.Open, added.Status);
        await _unitOfWork.Received(1).SaveChangesAsync(cancellationToken);
        Assert.Equal(new CreatedGate(added.Id, "C", 7, GateStatus.Open), result);
    }

    [Fact]
    public async Task HandleAsync_WithExistingGateCode_ThrowsAndSavesNothing()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        _gateRepository.ExistsAsync(GateCode.Create("A", 1), cancellationToken).Returns(true);

        GateAlreadyExistsException exception = await Assert.ThrowsAsync<GateAlreadyExistsException>(
            () => _handler.HandleAsync(new CreateGateCommand("A", 1), cancellationToken));

        Assert.Equal("GATE_ALREADY_EXISTS", exception.ErrorCode);
        _gateRepository.DidNotReceive().Add(Arg.Any<Gate>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("a", 1)]
    [InlineData("AB", 1)]
    [InlineData("", 1)]
    [InlineData("A", 0)]
    public async Task HandleAsync_WithInvalidGateCode_ThrowsWithoutDatabaseCalls(string concourse, int number)
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        await Assert.ThrowsAsync<InvalidGateCodeException>(
            () => _handler.HandleAsync(new CreateGateCommand(concourse, number), cancellationToken));

        await _gateRepository.DidNotReceive().ExistsAsync(Arg.Any<GateCode>(), Arg.Any<CancellationToken>());
        _gateRepository.DidNotReceive().Add(Arg.Any<Gate>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
