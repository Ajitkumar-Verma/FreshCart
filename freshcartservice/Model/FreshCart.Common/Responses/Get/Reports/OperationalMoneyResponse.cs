namespace FreshCart.Common.Responses.Get.Reports;

/// <summary>Dedicated response contract for OperationalMoney.</summary>
public sealed class OperationalMoneyResponse
{
    public string CurrencyCode { get; set; } = string.Empty;

    public decimal? Collected { get; set; }

    public decimal CompletedRefunds { get; set; }

    public int RefundCount { get; set; }
}
