using Console.Domain.Models;
using Console.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using WebService.Output;

namespace WebService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BestOrderController(BestOrderProvider bestOrderProvider, ILogger<BestOrderController> logger) : ControllerBase
{
    [HttpPost("calculate")]
    public ActionResult<OrderPlan> CalculateBestOrder([FromBody] CalculateOrderRequest request)
    {
        logger.LogInformation("Calculating best order for: type={OrderType}, amount={Amount}", request.Type, request.Amount);

        try
        {
            var plan = bestOrderProvider.GetBestOption(request.Type, request.Amount);
            
            if (plan.TotalExecutedAmount == 0)
            {
                return BadRequest("Cannot fulfill order with current balances.");
            }
            
            OutputCalculation.PrintPlan(plan);    
            
            return Ok(plan);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error when calculating best order");
            return BadRequest("Error when calculating best order");
        }
    }
}