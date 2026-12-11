using ResponseDTOs = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for OrderDetail.</summary>
public sealed class OrderDetailResponse
{
    public int RewardsRedeemed { get; set; }

    public bool RewardsEligible { get; set; }

    public decimal? IncludedGstAmount { get; set; }

    public byte? PaymentMethod { get; set; }

    public Guid? CheckoutRequestId { get; set; }

    public Guid Id { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public byte OrderStatus { get; set; }

    public byte PaymentStatus { get; set; }

    public decimal Subtotal { get; set; }

    public decimal DeliveryFee { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal GrandTotal { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }

    public string? RazorpayOrderId { get; set; }

    public string? RazorpayKeyId { get; set; }

    public bool IsShopScoped { get; set; }

    public ResponseDTOs.Get.Orders.OrderDocumentResponse? Document { get; set; }

    public IReadOnlyList<ResponseDTOs.Get.Orders.ShopOrderDetailResponse> ShopOrders { get; set; } = Array.Empty<ResponseDTOs.Get.Orders.ShopOrderDetailResponse>();
}
