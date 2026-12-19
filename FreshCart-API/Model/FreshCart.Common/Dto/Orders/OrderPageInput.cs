using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Orders;
public sealed class OrderPageInput : PageRequest
{
    [Range(ValidationLimits.OrdersOrderPageStatusMinimum, ValidationLimits.OrdersOrderPageStatusMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte? Status { get; set; }
}
