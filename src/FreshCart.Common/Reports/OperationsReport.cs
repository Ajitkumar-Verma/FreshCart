namespace FreshCart.Common.Reports;
public sealed class OperationsReport
{
    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public DateTime GeneratedAtUtc { get; set; }

    public bool PlatformScope { get; set; }

    public bool SlotsTruncated { get; set; }

    public OperationalMetrics Metrics { get; set; } = new();

    public IReadOnlyList<OperationalMoney> Money { get; set; } = Array.Empty<OperationalMoney>();

    public IReadOnlyList<SlotUtilization> Slots { get; set; } = Array.Empty<SlotUtilization>();
}
