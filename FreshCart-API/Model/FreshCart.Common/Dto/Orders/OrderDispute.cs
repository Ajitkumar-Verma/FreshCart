namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for OrderDispute.</summary>
public sealed class OrderDispute
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid RaisedByUserId { get; set; }

    public string Reason { get; set; } = string.Empty;

    public byte Status { get; set; }

    public string? Resolution { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? ResolvedOn { get; set; }

    public string OrderNumber { get; set; } = string.Empty;
}
