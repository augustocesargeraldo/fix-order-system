using Microsoft.AspNetCore.Mvc;
using OrderGenerator.Fix;
using OrderGenerator.Requests;
using Swashbuckle.AspNetCore.Annotations;

namespace OrderGenerator.Controllers;

/// <summary>
/// Controller to manage orders.
/// </summary>
[ApiController]
[Route("orders")]
[SwaggerTag("Operations related to sending and managing orders")]
public class OrdersController(IFixSenderService fixSenderService) : ControllerBase
{
    /// <summary>
    /// Send a new order to the FIX server.
    /// </summary>
    /// <param name="request">Order details</param>
    /// <returns>Confirmation of the submitted order</returns>
    /// <response code="200">Order sent successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="500">Server error while processing the order</response>
    [HttpPost]
    [SwaggerOperation(Summary = "Send new order", Description = "Sends a new buy or sell order to the FIX server. The order is validated before sending.")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(500)]
    public IActionResult SendOrder(OrderRequest request)
    {
        // FluentValidation auto-validation will handle invalid models and return 400.
        try
        {
            fixSenderService.SendOrder(
                request.Symbol,
                request.Quantity,
                request.Price,
                request.Side
            );            
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(503, ex.Message);
        }

        return Ok(new
        {
            message = "Order sent successfully",
            symbol = request.Symbol,
            quantity = request.Quantity,
            price = request.Price,
            side = request.Side.ToString()
        });
    }
}
