using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Shopping;

public sealed class WishlistItemRequest
{
    [Range(typeof(decimal), PurchaseLimits.MinimumQuantityText, PurchaseLimits.MaximumQuantityText)]
    public decimal Quantity { get; set; } = 1;
}
