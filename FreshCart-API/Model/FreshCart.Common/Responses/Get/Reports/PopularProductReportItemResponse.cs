namespace FreshCart.Common.Responses.Get.Reports;

/// <summary>Dedicated response contract for PopularProductReportItem.</summary>
public sealed class PopularProductReportItemResponse
{
    public string? CurrencyCode { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string UnitName { get; set; } = string.Empty;

    public decimal QuantitySold { get; set; }

    public decimal SalesTotal { get; set; }

    public int OrderCount { get; set; }
}
