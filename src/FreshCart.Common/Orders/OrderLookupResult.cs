namespace FreshCart.Common.Orders;

public sealed class OrderLookupResult : OrderSummary
{
    public string CustomerName { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public int ItemCount { get; set; }
}
