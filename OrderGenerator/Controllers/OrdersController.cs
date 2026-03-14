using Microsoft.AspNetCore.Mvc;
using OrderGenerator.Models;
using OrderGenerator.Services;

namespace OrderGenerator.Controllers;

[ApiController]
[Route("orders")]
public class OrdersController(IFixClientService fixService) : ControllerBase
{
    [HttpPost]
    public IActionResult SendOrder([FromBody] OrderRequest request)
    {
        fixService.SendOrder(
            request.Symbol,
            request.Quantity,
            request.Price,
            request.Side.ToString()
        );

        return Ok("Order sent");
    }
}
