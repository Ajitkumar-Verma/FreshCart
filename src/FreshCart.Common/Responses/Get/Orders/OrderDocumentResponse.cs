using ResponseDTOs = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for OrderDocument.</summary>
public sealed class OrderDocumentResponse
{
    public int RevisionNumber { get; set; }

    public string? RevisionReason { get; set; }

    public ResponseDTOs.Get.Tax.CheckoutTaxSummaryResponse? Tax { get; set; }

    public Guid OrderId { get; set; }

    public string DocumentNumber { get; set; } = string.Empty;

    public DateTime IssuedAtUtc { get; set; }

    public bool HistoricalDetailsAvailable { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerEmail { get; set; }

    public ResponseDTOs.Get.Shopping.AddressResponse? DeliveryAddress { get; set; }

    public string? CouponCode { get; set; }

    public ResponseDTOs.Get.Orders.OrderSummaryResponse Totals { get; set; } = new();

    public IReadOnlyList<ResponseDTOs.Get.Orders.OrderShipmentDocumentResponse> Shipments { get; set; } = Array.Empty<ResponseDTOs.Get.Orders.OrderShipmentDocumentResponse>();

    public ResponseDTOs.Get.Orders.PaymentRecordResponse? Payment { get; set; }

    public decimal AmountPaid { get; set; }

    public decimal AmountRefunded { get; set; }

    public decimal AmountDue { get; set; }

    public IReadOnlyList<ResponseDTOs.Get.Orders.OrderTimelineEntryResponse> Timeline { get; set; } = Array.Empty<ResponseDTOs.Get.Orders.OrderTimelineEntryResponse>();
}
