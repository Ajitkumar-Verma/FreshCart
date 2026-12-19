namespace FreshCart.Common.Responses.Get.Reports;

/// <summary>Dedicated response contract for OperationalMetrics.</summary>
public sealed class OperationalMetricsResponse
{
    public int Shipments { get; set; }

    public int Cancelled { get; set; }

    public int Delivered { get; set; }

    public int TimedDeliveries { get; set; }

    public decimal? AverageFulfilmentMinutes { get; set; }

    public int Substitutions { get; set; }

    public int ApprovedSubstitutions { get; set; }

    public int SupportCases { get; set; }

    public int AnsweredCases { get; set; }

    public decimal? AverageFirstResponseMinutes { get; set; }

    public int CurrentStockouts { get; set; }
}
