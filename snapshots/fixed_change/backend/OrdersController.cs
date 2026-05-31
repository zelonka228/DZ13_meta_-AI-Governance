using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(OrderPricingService pricingService) : ControllerBase
{
    [HttpPost("price")]
    public ActionResult<decimal> GetPrice([FromBody] List<OrderLine> items)
    {
        var total = pricingService.CalculateTotal(items);
        return Ok(total);
    }
}
