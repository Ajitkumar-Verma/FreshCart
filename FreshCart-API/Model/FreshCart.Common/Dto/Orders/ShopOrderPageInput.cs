using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Orders;
public sealed class ShopOrderPageInput : SortablePageRequest
{
    public byte? Status { get; set; }
}
