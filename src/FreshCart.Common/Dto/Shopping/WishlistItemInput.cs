using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Dto.Shopping;
public sealed class WishlistItemInput
{
    [Range(typeof(decimal), PurchaseLimits.MinimumQuantityText, PurchaseLimits.MaximumQuantityText, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal Quantity { get; set; } = 1;
}
