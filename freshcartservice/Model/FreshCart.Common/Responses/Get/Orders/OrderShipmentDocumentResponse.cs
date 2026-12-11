using ResponseDTOs = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for OrderShipmentDocument.</summary>
public sealed class OrderShipmentDocumentResponse
{
    public ResponseDTOs.Get.Orders.ShipmentTrackingResponse? Tracking { get; set; }

    public ResponseDTOs.Get.Tax.ShipmentTaxSummaryResponse? Tax { get; set; }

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

    public IReadOnlyList<ResponseDTOs.Get.Orders.OrderItemSummaryResponse> Items { get; set; } = Array.Empty<ResponseDTOs.Get.Orders.OrderItemSummaryResponse>();
}
