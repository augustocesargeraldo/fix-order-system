using Microsoft.AspNetCore.Mvc;
using OrderAccumulator.Responses;
using OrderAccumulator.Services;
using Swashbuckle.AspNetCore.Annotations;

namespace OrderAccumulator.Controllers;

[ApiController]
[Route("exposures")]
[SwaggerTag("Operations to read accumulated exposures")]
public class ExposureController(IExposureService exposureService) : ControllerBase
{
    /// <summary>
    /// Returns all exposures as a dictionary { symbol: exposure }.
    /// </summary>
    [HttpGet]
    [SwaggerOperation(Summary = "Get all exposures", Description = "Returns a dictionary with symbol keys and net exposure values.")]
    [ProducesResponseType(typeof(AllExposuresResponse), 200)]
    public IActionResult GetAll()
    {
        return Ok(new AllExposuresResponse { Exposures = exposureService.GetAllExposures() });
    }

    /// <summary>
    /// Returns the exposure for a single symbol.
    /// </summary>
    [HttpGet("{symbol}")]
    [SwaggerOperation(Summary = "Get exposure by symbol", Description = "Returns net exposure for the provided symbol.")]
    [ProducesResponseType(typeof(ExposureResponse), 200)]
    public IActionResult Get(string symbol)
    {
        var exposure = exposureService.GetExposure(symbol);

        return Ok(new ExposureResponse
        {
            Symbol = symbol,
            Value = exposure
        });
    }
}
