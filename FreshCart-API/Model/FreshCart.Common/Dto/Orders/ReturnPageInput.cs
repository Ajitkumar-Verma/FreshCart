using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Orders;
public sealed class ReturnPageInput : SortablePageRequest
{
    public byte? Status { get; set; }
}
