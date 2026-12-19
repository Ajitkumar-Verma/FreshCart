using DTOs = FreshCart.Common.Dto;
namespace FreshCart.Common.Dto.Reports;

/// <summary>Dedicated dto contract for OperationsReport.</summary>
public sealed class OperationsReport
{
    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public DateTime GeneratedAtUtc { get; set; }

    public bool PlatformScope { get; set; }

    public bool SlotsTruncated { get; set; }

    public DTOs.Reports.OperationalMetrics Metrics { get; set; } = new();

    public IReadOnlyList<DTOs.Reports.OperationalMoney> Money { get; set; } = Array.Empty<DTOs.Reports.OperationalMoney>();

    public IReadOnlyList<DTOs.Reports.SlotUtilization> Slots { get; set; } = Array.Empty<DTOs.Reports.SlotUtilization>();
}
