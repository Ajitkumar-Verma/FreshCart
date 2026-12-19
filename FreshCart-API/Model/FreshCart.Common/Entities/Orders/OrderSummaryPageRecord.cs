using FreshCart.Common.Entities.Paging;

namespace FreshCart.Common.Entities.Orders;
/// <summary>One row of the customer order page procedure.</summary>
public sealed class OrderSummaryPageRecord : PagedRecord
{
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid UserId { get; set; }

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
}
