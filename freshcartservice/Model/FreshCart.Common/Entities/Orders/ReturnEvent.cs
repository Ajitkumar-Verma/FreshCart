namespace FreshCart.Common.Entities.Orders;
public sealed class ReturnEvent
{
    public byte Status { get; set; }

    public string? Note { get; set; }

    public Guid? RefundId { get; set; }

    public string ActorName { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }
}
