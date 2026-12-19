namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for OrderDispute.</summary>
public sealed class OrderDisputeResponse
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
