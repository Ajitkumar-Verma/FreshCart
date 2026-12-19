using FreshCart.Common.Entities.Paging;

namespace FreshCart.Common.Entities.Orders;
/// <summary>One row of the pending refund page procedure.</summary>
public sealed class RefundPageRecord : PagedRecord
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
