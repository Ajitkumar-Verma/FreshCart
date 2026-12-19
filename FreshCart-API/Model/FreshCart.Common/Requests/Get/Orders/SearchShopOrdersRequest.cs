using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;

namespace FreshCart.Common.Requests.Get.Orders;

/// <summary>Query string of the shop order page: page, pageSize, query (order number or branch), sort (order, status, delivery, branch, total, createdOn), direction (asc, desc) and the optional status filter.</summary>
public sealed class SearchShopOrdersRequest : SortablePageRequest
{
    [Range(ValidationLimits.OrdersOrderPageStatusMinimum, ValidationLimits.OrdersOrderPageStatusMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte? Status { get; set; }
}
