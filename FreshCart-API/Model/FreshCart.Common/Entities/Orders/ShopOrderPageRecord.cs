using FreshCart.Common.Entities.Paging;

namespace FreshCart.Common.Entities.Orders;
/// <summary>One row of the shop order page procedure: the shop order with the branch name; <c>TotalCount</c> is the number of matches.</summary>
public sealed class ShopOrderPageRecord : PagedRecord
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid ShopId { get; set; }

    public Guid ShopBranchId { get; set; }

    public byte Status { get; set; }

    public decimal DeliveryFee { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public decimal ShopOrderTotal { get; set; }

    public string? DeliveryInstructions { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public string? BranchName { get; set; }
}
