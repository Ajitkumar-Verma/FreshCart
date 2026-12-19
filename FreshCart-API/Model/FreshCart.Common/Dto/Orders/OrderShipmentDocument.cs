using DTOs = FreshCart.Common.Dto;
namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for OrderShipmentDocument.</summary>
public sealed class OrderShipmentDocument
{
    public DTOs.Orders.ShipmentTracking? Tracking { get; set; }

    public DTOs.Tax.ShipmentTaxSummary? Tax { get; set; }

    public Guid ShopOrderId { get; set; }

    public Guid ShopId { get; set; }

    public string? ShopName { get; set; }

    public string? BranchName { get; set; }

    public string? DispatchAddress { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public TimeSpan? StartsAt { get; set; }

    public TimeSpan? EndsAt { get; set; }

    public byte Status { get; set; }

    public decimal Subtotal { get; set; }

    public decimal DeliveryFee { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal? GrandTotal { get; set; }

    public IReadOnlyList<DTOs.Orders.OrderItemSummary> Items { get; set; } = Array.Empty<DTOs.Orders.OrderItemSummary>();
}
