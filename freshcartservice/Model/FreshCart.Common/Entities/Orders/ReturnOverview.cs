using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Orders;
public sealed class ReturnOverview
{
    public IReadOnlyList<Entities.Orders.ReturnRecord> Requests { get; set; } = Array.Empty<Entities.Orders.ReturnRecord>();

    public IReadOnlyList<Entities.Orders.ReturnOption> EligibleItems { get; set; } = Array.Empty<Entities.Orders.ReturnOption>();
}
