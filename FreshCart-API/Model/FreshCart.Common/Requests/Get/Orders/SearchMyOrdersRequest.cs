using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Contracts;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Get.Orders;

/// <summary>Query string of the customer order page: page, pageSize, query (order number or product), sort (number, status, payment, total, createdOn), direction (asc, desc), the optional status filter and the optional first and last order date (yyyy-MM-dd, UTC, inclusive).</summary>
public sealed class SearchMyOrdersRequest : SortablePageRequest
{
    [Range(ValidationLimits.OrdersOrderPageStatusMinimum, ValidationLimits.OrdersOrderPageStatusMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte? Status { get; set; }

    public DateOnly? From { get; set; }

    public DateOnly? To { get; set; }
}
