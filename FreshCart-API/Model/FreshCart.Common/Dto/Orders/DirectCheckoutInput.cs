using DTOs = FreshCart.Common.Dto;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Orders;
public sealed class DirectCheckoutInput : DTOs.Orders.CheckoutInput
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public DTOs.Orders.DirectPurchaseInput Item { get; set; } = new();
}
