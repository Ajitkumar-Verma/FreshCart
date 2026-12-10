using Responses = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for OrderDocument.</summary>
public sealed class OrderDocumentResponse
{
    public int RevisionNumber { get; set; }

    public string? RevisionReason { get; set; }

    public Responses.Get.Tax.CheckoutTaxSummaryResponse? Tax { get; set; }

    public Guid OrderId { get; set; }

    public string DocumentNumber { get; set; } = string.Empty;

    public DateTime IssuedAtUtc { get; set; }

    public bool HistoricalDetailsAvailable { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerEmail { get; set; }

    public Responses.Get.Shopping.AddressResponse? DeliveryAddress { get; set; }

    public string? CouponCode { get; set; }

    public Responses.Get.Orders.OrderSummaryResponse Totals { get; set; } = new();

    public IReadOnlyList<Responses.Get.Orders.OrderShipmentDocumentResponse> Shipments { get; set; } = Array.Empty<Responses.Get.Orders.OrderShipmentDocumentResponse>();

    public Responses.Get.Orders.PaymentRecordResponse? Payment { get; set; }

    public decimal AmountPaid { get; set; }

    public decimal AmountRefunded { get; set; }

    public decimal AmountDue { get; set; }

    public IReadOnlyList<Responses.Get.Orders.OrderTimelineEntryResponse> Timeline { get; set; } = Array.Empty<Responses.Get.Orders.OrderTimelineEntryResponse>();
}
