using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Post.Shopping;

/// <summary>Dedicated input contract for CartItemRequest.</summary>
public sealed class AddCartItemRequest
{
    [Range(typeof(decimal), PurchaseLimits.MinimumQuantityText, PurchaseLimits.MaximumQuantityText, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal Quantity { get; set; }
}
