namespace FreshCart.Common.Dto.Reports;

/// <summary>Dedicated dto contract for SalesSummary.</summary>
public sealed class SalesSummary
{
    public string? CurrencyCode { get; set; }

    public int OrderCount { get; set; }

    public decimal Subtotal { get; set; }

    public decimal DeliveryFees { get; set; }

    public decimal Discounts { get; set; }

    public decimal GrossTotal { get; set; }
}
