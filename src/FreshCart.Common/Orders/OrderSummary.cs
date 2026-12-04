namespace FreshCart.Common.Orders;

public class OrderSummary
{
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
