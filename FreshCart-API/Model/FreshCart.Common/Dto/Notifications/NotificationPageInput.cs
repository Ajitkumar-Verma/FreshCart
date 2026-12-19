using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Notifications;
public sealed class NotificationPageInput : SortablePageRequest
{
    public bool? Unread { get; set; }

    public string? Kind { get; set; }

    public DateOnly? Since { get; set; }
}
