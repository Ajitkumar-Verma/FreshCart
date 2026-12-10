namespace FreshCart.Common.Orders;

public sealed class OrderDocument
{
    public int RevisionNumber { get; set; }

    public string? RevisionReason { get; set; }
    public FreshCart.Common.Tax.CheckoutTaxSummary? Tax { get; set; }

    public Guid OrderId { get; set; }

    public string DocumentNumber { get; set; } = string.Empty;

    public DateTime IssuedAtUtc { get; set; }

    public bool HistoricalDetailsAvailable { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerEmail { get; set; }

    public FreshCart.Common.Shopping.Address? DeliveryAddress { get; set; }

    public string? CouponCode { get; set; }

    public OrderSummary Totals { get; set; } = new();

    public IReadOnlyList<OrderShipmentDocument> Shipments { get; set; } = Array.Empty<OrderShipmentDocument>();

    public PaymentRecord? Payment { get; set; }

    public decimal AmountPaid { get; set; }

    public decimal AmountRefunded { get; set; }

    public decimal AmountDue { get; set; }

    public IReadOnlyList<OrderTimelineEntry> Timeline { get; set; } = Array.Empty<OrderTimelineEntry>();
}

