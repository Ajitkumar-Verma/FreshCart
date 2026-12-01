namespace FreshCart.Common.Orders;

public sealed class ShopOrderDetail : ShopOrderSummary
{
    public IReadOnlyList<OrderItemSummary> Items { get; set; } = Array.Empty<OrderItemSummary>();
}
