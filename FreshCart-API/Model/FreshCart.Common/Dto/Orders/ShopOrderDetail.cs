using DTOs = FreshCart.Common.Dto;
namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for ShopOrderDetail.</summary>
public sealed class ShopOrderDetail
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid ShopId { get; set; }

    public Guid ShopBranchId { get; set; }

    public byte Status { get; set; }

    public decimal DeliveryFee { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public decimal ShopOrderTotal { get; set; }

    public string? DeliveryInstructions { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public DTOs.Orders.ShipmentTracking? Tracking { get; set; }

    public IReadOnlyList<DTOs.Orders.OrderItemSummary> Items { get; set; } = Array.Empty<DTOs.Orders.OrderItemSummary>();
}
