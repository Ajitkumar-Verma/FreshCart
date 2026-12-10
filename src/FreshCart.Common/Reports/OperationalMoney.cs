namespace FreshCart.Common.Reports;
public sealed class OperationalMoney
{
    public string CurrencyCode { get; set; } = string.Empty;

    public decimal? Collected { get; set; }

    public decimal CompletedRefunds { get; set; }

    public int RefundCount { get; set; }
}
