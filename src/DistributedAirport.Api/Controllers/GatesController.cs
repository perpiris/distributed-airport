using DistributedAirport.Api.Contracts.Requests;
using DistributedAirport.Api.Contracts.Responses;
using DistributedAirport.Application.Gates.CreateGate;
using Microsoft.AspNetCore.Mvc;

namespace DistributedAirport.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class GatesController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<GateResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<GateResponse>> CreateGate(
        CreateGateRequest request,
        [FromServices] CreateGateHandler handler,
        CancellationToken cancellationToken)
    {
        CreatedGate gate = await handler.HandleAsync(request.ToCommand(), cancellationToken);

        // No "get gate by id" endpoint exists yet, so the response has no Location header.
        return StatusCode(StatusCodes.Status201Created, gate.ToResponse());
    }
}
