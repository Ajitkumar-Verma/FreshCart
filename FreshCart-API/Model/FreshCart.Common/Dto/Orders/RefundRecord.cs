namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for RefundRecord.</summary>
public sealed class RefundRecord
{
    public byte SourceKind { get; set; }

    public Guid Id { get; set; }

    public Guid PaymentId { get; set; }

    public Guid OrderId { get; set; }

    public decimal Amount { get; set; }

    public string Reason { get; set; } = string.Empty;

    public byte Status { get; set; }

    public string? GatewayReference { get; set; }

    public DateTime CreatedOn { get; set; }

    public string OrderNumber { get; set; } = string.Empty;
}
