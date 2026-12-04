namespace FreshCart.Common.Orders;

public sealed class CheckoutRequestStatus
{
    public Guid RequestId { get; set; }

    public bool Completed { get; set; }

    public bool InProgress { get; set; }

    public bool NeedsReconciliation { get; set; }

    public OrderSummary? Order { get; set; }
}
