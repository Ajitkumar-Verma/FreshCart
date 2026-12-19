using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;

namespace FreshCart.Common.Requests.Get.Notifications;

/// <summary>Query string of the notification list: page (from 1), pageSize (1 to 100), query (title or message), sort (createdOn, title), direction (asc or desc), unread (true for unread only), kind (order or product) and since (a date, UTC; notifications created on or after it).</summary>
public sealed class SearchNotificationsRequest : SortablePageRequest
{
    public bool? Unread { get; set; }

    [RegularExpression(ValidationPatterns.NotificationKindPattern, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.RegularExpression)]
    public string? Kind { get; set; }

    public DateOnly? Since { get; set; }
}
