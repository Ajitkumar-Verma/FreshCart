using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Orders;
public sealed class ShopOrderDetail : Entities.Orders.ShopOrderSummary
{
    public Entities.Orders.ShipmentTracking? Tracking { get; set; }

    public IReadOnlyList<Entities.Orders.OrderItemSummary> Items { get; set; } = Array.Empty<Entities.Orders.OrderItemSummary>();
}
