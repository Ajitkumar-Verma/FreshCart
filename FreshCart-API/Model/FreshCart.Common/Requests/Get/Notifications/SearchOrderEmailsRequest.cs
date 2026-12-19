using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;

namespace FreshCart.Common.Requests.Get.Notifications;

/// <summary>Query string of the administrator order email page: page, pageSize, query (recipient or subject), sort (subject, recipient, status, attempts, createdOn), direction (asc, desc) and the optional status filter.</summary>
public sealed class SearchOrderEmailsRequest : SortablePageRequest
{
    [Range(ValidationLimits.OrdersOrderEmailPageStatusMinimum, ValidationLimits.OrdersOrderEmailPageStatusMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte? Status { get; set; }
}
