using Responses = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for OrderShipmentDocument.</summary>
public sealed class OrderShipmentDocumentResponse
{
    public Responses.Get.Orders.ShipmentTrackingResponse? Tracking { get; set; }

    public Responses.Get.Tax.ShipmentTaxSummaryResponse? Tax { get; set; }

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

    public IReadOnlyList<Responses.Get.Orders.OrderItemSummaryResponse> Items { get; set; } = Array.Empty<Responses.Get.Orders.OrderItemSummaryResponse>();
}
