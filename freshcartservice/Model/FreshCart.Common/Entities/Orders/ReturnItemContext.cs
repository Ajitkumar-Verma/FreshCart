namespace FreshCart.Common.Entities.Orders;
public sealed class ReturnItemContext
{
    public Guid OrderItemId { get; set; }

    public Guid ProductId { get; set; }

    public Guid? ProductVariantId { get; set; }

    public Guid ShopId { get; set; }

    public Guid ShopOrderId { get; set; }

    public string ShopName { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal LineTotal { get; set; }

    public byte Status { get; set; }

    public DateTime? DeliveredAt { get; set; }
}
