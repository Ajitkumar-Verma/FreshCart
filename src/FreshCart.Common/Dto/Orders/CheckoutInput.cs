using DTOs = FreshCart.Common.Dto;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Orders;
public class CheckoutInput
{
    [Range(0, 1000000000, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public int RewardPoints { get; set; }

    public Guid? RequestId { get; set; }

    [MaxLength(FreshCart.Common.Constants.CartPolicy.MaximumSelectedProducts, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public IReadOnlyList<Guid>? SelectedProductVariantIds { get; set; }

    [Required(ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Required)]
    public Guid AddressId { get; set; }

    [Required(ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Required)]
    public IReadOnlyList<DTOs.Orders.ShopCheckoutSelectionInput> Shops { get; set; } = Array.Empty<DTOs.Orders.ShopCheckoutSelectionInput>();

    [MaxLength(FreshCart.Common.Constants.CartPolicy.MaximumSelectedProducts, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public IReadOnlyList<DTOs.Orders.CheckoutItemSubstitutionPreferenceInput> SubstitutionPreferences { get; set; } = Array.Empty<DTOs.Orders.CheckoutItemSubstitutionPreferenceInput>();

    [MaxLength(40, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? CouponCode { get; set; }

    public byte PaymentMethod { get; set; }
}
