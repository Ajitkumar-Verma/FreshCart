namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for ReturnEvent.</summary>
public sealed class ReturnEvent
{
    public byte Status { get; set; }

    public string? Note { get; set; }

    public Guid? RefundId { get; set; }

    public string ActorName { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }
}
