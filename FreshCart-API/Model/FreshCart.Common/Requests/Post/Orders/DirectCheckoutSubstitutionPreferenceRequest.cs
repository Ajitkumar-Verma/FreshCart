using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Dedicated input contract for CheckoutItemSubstitutionPreference.</summary>
public sealed class DirectCheckoutSubstitutionPreferenceRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public Guid ProductVariantId { get; set; }

    [Range(ValidationLimits.OrdersCheckoutItemSubstitutionPreferencePreferenceMinimum, ValidationLimits.OrdersCheckoutItemSubstitutionPreferencePreferenceMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte Preference { get; set; }

    [Range(typeof(decimal), PurchaseLimits.MinimumQuantityText, PurchaseLimits.MaximumQuantityText, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal? MaximumUnitPrice { get; set; }
}
