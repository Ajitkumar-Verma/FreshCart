namespace FreshCart.Common.Responses.Get.Reports;

/// <summary>Dedicated response contract for SalesSummary.</summary>
public sealed class SalesSummaryResponse
{
    public string? CurrencyCode { get; set; }

    public int OrderCount { get; set; }

    public decimal Subtotal { get; set; }

    public decimal DeliveryFees { get; set; }

    public decimal Discounts { get; set; }

    public decimal GrossTotal { get; set; }
}
