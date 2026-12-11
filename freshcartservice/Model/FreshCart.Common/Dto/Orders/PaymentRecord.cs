namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for PaymentRecord.</summary>
public sealed class PaymentRecord
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public byte Method { get; set; }

    public byte Status { get; set; }

    public decimal Amount { get; set; }

    public string? GatewayReference { get; set; }

    public string? GatewayOrderId { get; set; }

    public DateTime? PaidAt { get; set; }
}
