using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Orders;
public sealed class OrderDetail : Entities.Orders.OrderSummary
{
    public bool IsShopScoped { get; set; }

    public Entities.Orders.OrderDocument? Document { get; set; }

    public IReadOnlyList<Entities.Orders.ShopOrderDetail> ShopOrders { get; set; } = Array.Empty<Entities.Orders.ShopOrderDetail>();
}
