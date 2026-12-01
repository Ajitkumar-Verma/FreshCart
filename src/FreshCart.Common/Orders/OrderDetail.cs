namespace FreshCart.Common.Orders;

public sealed class OrderDetail : OrderSummary
{
    public IReadOnlyList<ShopOrderDetail> ShopOrders { get; set; } = Array.Empty<ShopOrderDetail>();
}
