using FreshCart.Common.Entities.Paging;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.Common.Entities.Orders;
/// <summary>One row of the shop return request page procedure; the service fills <c>History</c>.</summary>
public sealed class ReturnPageRecord : PagedRecord
{
    public string CurrencyCode { get; set; } = string.Empty;

    public IReadOnlyList<Entities.Orders.ReturnEvent> History { get; set; } = Array.Empty<Entities.Orders.ReturnEvent>();

    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid ShopOrderId { get; set; }

    public Guid OrderItemId { get; set; }

    public Guid ShopId { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal EstimatedRefund { get; set; }

    public string Reason { get; set; } = string.Empty;

    public byte Status { get; set; }

    public string? Note { get; set; }

    public Guid? RefundId { get; set; }

    public DateTime CreatedOn { get; set; }
}
