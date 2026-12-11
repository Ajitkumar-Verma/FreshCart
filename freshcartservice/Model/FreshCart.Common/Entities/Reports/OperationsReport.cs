using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Reports;
public sealed class OperationsReport
{
    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public DateTime GeneratedAtUtc { get; set; }

    public bool PlatformScope { get; set; }

    public bool SlotsTruncated { get; set; }

    public Entities.Reports.OperationalMetrics Metrics { get; set; } = new();

    public IReadOnlyList<Entities.Reports.OperationalMoney> Money { get; set; } = Array.Empty<Entities.Reports.OperationalMoney>();

    public IReadOnlyList<Entities.Reports.SlotUtilization> Slots { get; set; } = Array.Empty<Entities.Reports.SlotUtilization>();
}
