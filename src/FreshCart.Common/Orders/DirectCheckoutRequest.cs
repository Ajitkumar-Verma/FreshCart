using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Orders;
public sealed class DirectCheckoutRequest : CheckoutRequest
{
    [Required(ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Required)]
    public DirectPurchaseRequest Item { get; set; } = new();
}
