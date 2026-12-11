using Entities = FreshCart.Common.Entities;
using System.Text;

namespace FreshCart.Service.Reports;
internal static class OperationsCsv
{
    public static byte[] Render(Entities.Reports.OperationsReport report)
    {
        var csv = new StringBuilder();
        void Row(params object? [] values) => csv.AppendLine(string.Join(",", values.Select(ReportCsv.Cell)));
        Row("Section", "Metric / shop", "Branch / currency", "Value / window", "Capacity", "Reference capacity", "Bookings", "Peak daily bookings", "Reference usage percent");
        Row("Metadata", "From UTC date", "", report.FromDate.ToString("yyyy-MM-dd"));
        Row("Metadata", "To UTC date inclusive", "", report.ToDate.ToString("yyyy-MM-dd"));
        Row("Metadata", "Generated UTC", "", report.GeneratedAtUtc.ToString("O"));
        Row("Metadata", "Scope", "", report.PlatformScope ? "Platform" : "Selected shop");
        Row("Definition", "Shipments, proposals and support cases use their UTC creation cohort. Counts reflect current state; timing averages exclude missing history.");
        Row("Definition", "Money uses the order creation cohort and all receipts/completed refunds to generation time. No currency conversion.");
        Row("Definition", report.PlatformScope ? "Platform refunds include all sources." : "Shop refunds include only linked returns. Parent cash receipts and unallocated refunds are excluded.");
        Row("Definition", "Stockouts are current zero-stock records in active branches. Slot bookings use delivery dates; capacity is a current reference, not historical capacity.");
        Row("Metadata", "Slot rows truncated", "", report.SlotsTruncated);
        var m = report.Metrics;
        Row("Metrics", "Shipments", "", m.Shipments);
        Row("Metrics", "Cancelled", "", m.Cancelled);
        Row("Metrics", "Delivered", "", m.Delivered);
        Row("Metrics", "Timed deliveries", "", m.TimedDeliveries);
        Row("Metrics", "Average fulfilment minutes", "", m.AverageFulfilmentMinutes);
        Row("Metrics", "Substitution proposals", "", m.Substitutions);
        Row("Metrics", "Approved proposals", "", m.ApprovedSubstitutions);
        Row("Metrics", "Support cases", "", m.SupportCases);
        Row("Metrics", "Answered cases", "", m.AnsweredCases);
        Row("Metrics", "Average first response minutes", "", m.AverageFirstResponseMinutes);
        Row("Metrics", "Current stockouts", "", m.CurrentStockouts);
        foreach (var amount in report.Money)
        {
            if (amount.Collected.HasValue)
                Row("Money", "Cash collected", amount.CurrencyCode, amount.Collected);
            Row("Money", report.PlatformScope ? "Completed refunds" : "Linked return refunds", amount.CurrencyCode, amount.CompletedRefunds);
            Row("Money", "Completed refund count", amount.CurrencyCode, amount.RefundCount);
        }

        foreach (var slot in report.Slots)
            Row("Slot reference", slot.ShopName, slot.BranchName, $"{slot.StartsAt:hh\\:mm}–{slot.EndsAt:hh\\:mm}", slot.CurrentDailyCapacity, slot.ReferenceCapacity, slot.Bookings, slot.PeakDailyBookings, slot.ReferenceUsagePercent);

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
    }
}
