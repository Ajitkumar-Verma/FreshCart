using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Put.Shopping;

/// <summary>Dedicated input contract for WishlistItemRequest.</summary>
public sealed class UpdateItemQuantityWishlistItemRequest
{
    [Range(typeof(decimal), PurchaseLimits.MinimumQuantityText, PurchaseLimits.MaximumQuantityText, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal Quantity { get; set; } = 1;
}
