namespace FreshCart.Common.Orders;

public sealed class ShopOrderDetail : ShopOrderSummary
{
    public ShipmentTracking? Tracking { get; set; }

    public IReadOnlyList<OrderItemSummary> Items { get; set; } = Array.Empty<OrderItemSummary>();
}
