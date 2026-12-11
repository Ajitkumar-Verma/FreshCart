using DTOs = FreshCart.Common.Dto;
namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for CheckoutRequestStatus.</summary>
public sealed class CheckoutRequestStatus
{
    public Guid RequestId { get; set; }

    public bool Completed { get; set; }

    public bool InProgress { get; set; }

    public bool NeedsReconciliation { get; set; }

    public DTOs.Orders.OrderSummary? Order { get; set; }
}
