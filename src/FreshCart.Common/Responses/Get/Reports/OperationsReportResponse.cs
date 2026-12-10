using Responses = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Reports;

/// <summary>Dedicated response contract for OperationsReport.</summary>
public sealed class OperationsReportResponse
{
    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public DateTime GeneratedAtUtc { get; set; }

    public bool PlatformScope { get; set; }

    public bool SlotsTruncated { get; set; }

    public Responses.Get.Reports.OperationalMetricsResponse Metrics { get; set; } = new();

    public IReadOnlyList<Responses.Get.Reports.OperationalMoneyResponse> Money { get; set; } = Array.Empty<Responses.Get.Reports.OperationalMoneyResponse>();

    public IReadOnlyList<Responses.Get.Reports.SlotUtilizationResponse> Slots { get; set; } = Array.Empty<Responses.Get.Reports.SlotUtilizationResponse>();
}
