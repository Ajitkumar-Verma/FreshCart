using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;

namespace FreshCart.Common.Requests.Get.Orders;

/// <summary>Query string of the shop return request page: page, pageSize, query (order number, product or reason), sort (order, product, quantity, refund, status, createdOn), direction (asc, desc) and the optional status filter.</summary>
public sealed class SearchShopReturnsRequest : SortablePageRequest
{
    [Range(ValidationLimits.OrdersReturnPageStatusMinimum, ValidationLimits.OrdersReturnPageStatusMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte? Status { get; set; }
}
