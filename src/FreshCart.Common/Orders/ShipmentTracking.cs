namespace FreshCart.Common.Orders;

public sealed class ShipmentTracking : ShipmentTrackingRequest
{
    public Guid ShopOrderId { get; set; }

    public DateTime? UpdatedOn { get; set; }
}

