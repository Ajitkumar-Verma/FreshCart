
namespace FreshCart.Common.Orders;

public sealed class ReturnOverview
{
    public IReadOnlyList<ReturnRecord> Requests { get; set; } = Array.Empty<ReturnRecord>();

    public IReadOnlyList<ReturnOption> EligibleItems { get; set; } = Array.Empty<ReturnOption>();
}
