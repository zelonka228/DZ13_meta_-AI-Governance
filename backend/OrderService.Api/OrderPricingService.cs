public sealed class OrderPricingService
{
    public decimal CalculateTotal(List<OrderLine> items)
    {
        return items.Sum(x => x.Price * x.Quantity);
    }
}
