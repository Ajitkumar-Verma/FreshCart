using DTOs = FreshCart.Common.Dto;
namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for OrderDocument.</summary>
public sealed class OrderDocument
{
    public int RevisionNumber { get; set; }

    public string? RevisionReason { get; set; }

    public DTOs.Tax.CheckoutTaxSummary? Tax { get; set; }

    public Guid OrderId { get; set; }

    public string DocumentNumber { get; set; } = string.Empty;

    public DateTime IssuedAtUtc { get; set; }

    public bool HistoricalDetailsAvailable { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerEmail { get; set; }

    public DTOs.Shopping.Address? DeliveryAddress { get; set; }

    public string? CouponCode { get; set; }

    public DTOs.Orders.OrderSummary Totals { get; set; } = new();

    public IReadOnlyList<DTOs.Orders.OrderShipmentDocument> Shipments { get; set; } = Array.Empty<DTOs.Orders.OrderShipmentDocument>();

    public DTOs.Orders.PaymentRecord? Payment { get; set; }

    public decimal AmountPaid { get; set; }

    public decimal AmountRefunded { get; set; }

    public decimal AmountDue { get; set; }

    public IReadOnlyList<DTOs.Orders.OrderTimelineEntry> Timeline { get; set; } = Array.Empty<DTOs.Orders.OrderTimelineEntry>();
}
