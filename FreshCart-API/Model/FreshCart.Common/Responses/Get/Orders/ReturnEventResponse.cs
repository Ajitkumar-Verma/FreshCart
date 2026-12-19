namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for ReturnEvent.</summary>
public sealed class ReturnEventResponse
{
    public byte Status { get; set; }

    public string? Note { get; set; }

    public Guid? RefundId { get; set; }

    public string ActorName { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }
}
