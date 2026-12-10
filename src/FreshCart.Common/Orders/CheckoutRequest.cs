using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Orders;

public class CheckoutRequest
{
    public Guid? RequestId { get; set; }

    [MaxLength(FreshCart.Common.Constants.CartPolicy.MaximumSelectedProducts)]
    public IReadOnlyList<Guid>? SelectedProductVariantIds { get; set; }

    [Required]
    public Guid AddressId { get; set; }

    [Required]
    public IReadOnlyList<ShopCheckoutSelection> Shops { get; set; } = Array.Empty<ShopCheckoutSelection>();

    [MaxLength(FreshCart.Common.Constants.CartPolicy.MaximumSelectedProducts)]
    public IReadOnlyList<CheckoutItemSubstitutionPreference> SubstitutionPreferences { get; set; } = Array.Empty<CheckoutItemSubstitutionPreference>();

    [MaxLength(40)]
    public string? CouponCode { get; set; }

    public byte PaymentMethod { get; set; }
}
