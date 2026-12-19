namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for CheckoutAttempt.</summary>
public sealed class CheckoutAttempt
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid RequestId { get; set; }

    public string RequestHash { get; set; } = string.Empty;

    public string SnapshotHash { get; set; } = string.Empty;

    public Guid OrderId { get; set; }

    public decimal Amount { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public byte PaymentMethod { get; set; }

    public byte State { get; set; }

    public string? GatewayOrderId { get; set; }

    public Guid LeaseId { get; set; }

    public DateTime LeaseUntil { get; set; }

    public bool NeedsReconciliation { get; set; }
}
