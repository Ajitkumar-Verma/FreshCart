namespace FreshCart.Common.Reports;

public sealed class SalesSummary
{
    public int OrderCount { get; set; }

    public decimal Subtotal { get; set; }

    public decimal DeliveryFees { get; set; }

    public decimal Discounts { get; set; }

    public decimal GrossTotal { get; set; }
}
