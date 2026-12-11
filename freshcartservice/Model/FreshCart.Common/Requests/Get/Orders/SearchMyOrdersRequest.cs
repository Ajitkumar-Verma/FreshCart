using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Contracts;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Get.Orders;

/// <summary>Dedicated input contract for OrderPageRequest.</summary>
public sealed class SearchMyOrdersRequest
{
    [Range(ValidationLimits.OrdersOrderPagePageMinimum, PagingPolicy.MaximumPage, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int Page { get; set; } = ContractDefaults.InitialPage;

    [Range(ValidationLimits.OrdersOrderPagePageSizeMinimum, PagingPolicy.MaximumSize, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int PageSize { get; set; } = PagingPolicy.DefaultSize;

    [MaxLength(PagingPolicy.MaximumQueryLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Query { get; set; }

    [Range(ValidationLimits.OrdersOrderPageStatusMinimum, ValidationLimits.OrdersOrderPageStatusMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte? Status { get; set; }
}
