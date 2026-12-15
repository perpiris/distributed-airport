using DistributedAirport.Api.Contracts.Responses;
using DistributedAirport.Application.Airports.GetAirportInfo;
using Microsoft.AspNetCore.Mvc;

namespace DistributedAirport.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AirportInfoController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<AirportInfoResponse>(StatusCodes.Status200OK)]
    public ActionResult<AirportInfoResponse> GetAirportInfo([FromServices] GetAirportInfoHandler handler)
    {
        AirportInfo airportInfo = handler.Handle();
        return Ok(airportInfo.ToResponse());
    }
}
