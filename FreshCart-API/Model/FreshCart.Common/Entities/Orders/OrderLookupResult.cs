using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Orders;
public sealed class OrderLookupResult : Entities.Orders.OrderSummary
{
    public string CustomerName { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public int ItemCount { get; set; }
}
