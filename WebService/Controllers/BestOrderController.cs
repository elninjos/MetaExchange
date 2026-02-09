using Console.Domain.Models;
using Console.Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BestOrderController(BestOrderProvider bestOrderProvider) : ControllerBase
{
    [HttpPost("calculate")]
    public ActionResult<OrderPlan> CalculateBestOrder([FromBody] CalculateOrderRequest request)
    {
        var plan = bestOrderProvider.GetBestOption(request.Type, request.Amount);
        
        if (plan.TotalExecutedAmount == 0)
        {
            return BadRequest("Cannot fulfill order with current balances.");
        }

        return Ok(plan);
    }
}