using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Contracts;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Get.Orders;

/// <summary>Query string of the administrator order search page: page, pageSize, query (order number, customer, email or product), sort (number, customer, status, payment, total, createdOn), direction (asc, desc) and the optional status filter.</summary>
public sealed class SearchOrdersRequest : SortablePageRequest
{
    [Range(ValidationLimits.OrdersOrderPageStatusMinimum, ValidationLimits.OrdersOrderPageStatusMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte? Status { get; set; }
}
