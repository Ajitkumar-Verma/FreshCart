using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Orders;
public sealed class OrderDocument
{
    public int RevisionNumber { get; set; }

    public string? RevisionReason { get; set; }

    public Entities.Tax.CheckoutTaxSummary? Tax { get; set; }

    public Guid OrderId { get; set; }

    public string DocumentNumber { get; set; } = string.Empty;

    public DateTime IssuedAtUtc { get; set; }

    public bool HistoricalDetailsAvailable { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerEmail { get; set; }

    public Entities.Shopping.Address? DeliveryAddress { get; set; }

    public string? CouponCode { get; set; }

    public Entities.Orders.OrderSummary Totals { get; set; } = new();

    public IReadOnlyList<Entities.Orders.OrderShipmentDocument> Shipments { get; set; } = Array.Empty<Entities.Orders.OrderShipmentDocument>();

    public Entities.Orders.PaymentRecord? Payment { get; set; }

    public decimal AmountPaid { get; set; }

    public decimal AmountRefunded { get; set; }

    public decimal AmountDue { get; set; }

    public IReadOnlyList<Entities.Orders.OrderTimelineEntry> Timeline { get; set; } = Array.Empty<Entities.Orders.OrderTimelineEntry>();
}
