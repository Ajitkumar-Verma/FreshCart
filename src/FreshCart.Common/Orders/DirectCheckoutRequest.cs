using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Orders;

public sealed class DirectCheckoutRequest : CheckoutRequest
{
    [Required]
    public DirectPurchaseRequest Item { get; set; } = new();
}
