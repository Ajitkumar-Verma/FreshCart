namespace FreshCart.Common.Orders;

public sealed class OrderDetail : OrderSummary
{
    public bool IsShopScoped { get; set; }

    public OrderDocument? Document { get; set; }

    public IReadOnlyList<ShopOrderDetail> ShopOrders { get; set; } = Array.Empty<ShopOrderDetail>();
}
