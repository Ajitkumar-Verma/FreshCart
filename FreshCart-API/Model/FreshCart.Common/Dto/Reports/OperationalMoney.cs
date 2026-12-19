namespace FreshCart.Common.Dto.Reports;

/// <summary>Dedicated dto contract for OperationalMoney.</summary>
public sealed class OperationalMoney
{
    public string CurrencyCode { get; set; } = string.Empty;

    public decimal? Collected { get; set; }

    public decimal CompletedRefunds { get; set; }

    public int RefundCount { get; set; }
}
