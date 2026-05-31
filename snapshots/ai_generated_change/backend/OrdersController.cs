using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    [HttpPost("price")]
    public ActionResult<decimal> GetPrice([FromBody] List<OrderLine> items)
    {
        // AI-generated mistake: business rule moved to controller.
        var total = items.Sum(x => x.Price * x.Quantity);
        return Ok(total);
    }
}

public sealed record OrderLine(decimal Price, int Quantity);
