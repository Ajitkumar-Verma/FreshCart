namespace FreshCart.Common.Entities.Reports;
public sealed class PopularProductReportItem
{
    public string? CurrencyCode { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string UnitName { get; set; } = string.Empty;

    public decimal QuantitySold { get; set; }

    public decimal SalesTotal { get; set; }

    public int OrderCount { get; set; }
}
