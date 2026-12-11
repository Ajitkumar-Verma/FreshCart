using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Orders;
public sealed class CheckoutRequestStatus
{
    public Guid RequestId { get; set; }

    public bool Completed { get; set; }

    public bool InProgress { get; set; }

    public bool NeedsReconciliation { get; set; }

    public Entities.Orders.OrderSummary? Order { get; set; }
}
