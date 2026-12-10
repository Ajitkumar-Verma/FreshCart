using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Orders;

public sealed class CheckoutItemSubstitutionPreference
{
    [Required]
    public Guid ProductVariantId { get; set; }

    [Range(0, 2)]
    public byte Preference { get; set; }

    [Range(typeof(decimal), PurchaseLimits.MinimumQuantityText, PurchaseLimits.MaximumQuantityText)]
    public decimal? MaximumUnitPrice { get; set; }
}
