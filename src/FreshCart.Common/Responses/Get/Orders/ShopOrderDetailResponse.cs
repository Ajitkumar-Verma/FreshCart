using Responses = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for ShopOrderDetail.</summary>
public sealed class ShopOrderDetailResponse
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

    public Responses.Get.Orders.ShipmentTrackingResponse? Tracking { get; set; }

    public IReadOnlyList<Responses.Get.Orders.OrderItemSummaryResponse> Items { get; set; } = Array.Empty<Responses.Get.Orders.OrderItemSummaryResponse>();
}
