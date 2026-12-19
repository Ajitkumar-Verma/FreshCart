using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Notifications;
public sealed class OrderEmailPageInput : SortablePageRequest
{
    public byte? Status { get; set; }
}
