using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Dto.Orders;
public sealed class OrderStatusInput
{
    [Range(OrderStatuses.Confirmed, OrderStatuses.Cancelled, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte Status { get; set; }

    [MaxLength(ValidationLimits.OrdersOrderStatusNoteMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Note { get; set; }

    [MaxLength(ValidationLimits.OrdersOrderStatusCustomerNoteMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? CustomerNote { get; set; }
}
