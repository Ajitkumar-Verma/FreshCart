using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Orders;
public sealed class ShipmentTracking : Entities.Orders.ShipmentTrackingDetails
{
    public Guid ShopOrderId { get; set; }

    public DateTime? UpdatedOn { get; set; }
}
