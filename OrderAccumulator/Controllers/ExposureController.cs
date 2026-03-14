using Microsoft.AspNetCore.Mvc;
using OrderAccumulator.Services;

namespace OrderAccumulator.Controllers;

[ApiController]
[Route("exposures")]
public class ExposureController(OrderService orderService) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(orderService.GetAll());
    }

    [HttpGet("{symbol}")]
    public IActionResult Get(string symbol)
    {
        var exposure = orderService.GetExposure(symbol);

        return Ok(new
        {
            symbol,
            exposure
        });
    }
}
