namespace FreshCart.Common.Orders;

public sealed class CheckoutQuote
{
    public FreshCart.Common.Tax.CheckoutTaxSummary? Tax { get; set; }

    public decimal Subtotal { get; set; }

    public decimal DeliveryFee { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal GrandTotal { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;
}

