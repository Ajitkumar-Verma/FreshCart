using DTOs = FreshCart.Common.Dto;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Orders;
public class CheckoutInput
{
    [Range(ValidationLimits.OrdersCheckoutRewardPointsMinimum, ValidationLimits.OrdersCheckoutRewardPointsMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int RewardPoints { get; set; }

    public Guid? RequestId { get; set; }

    [MaxLength(FreshCart.Common.Constants.CartPolicy.MaximumSelectedProducts, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public IReadOnlyList<Guid>? SelectedProductVariantIds { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public Guid AddressId { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public IReadOnlyList<DTOs.Orders.ShopCheckoutSelectionInput> Shops { get; set; } = Array.Empty<DTOs.Orders.ShopCheckoutSelectionInput>();

    [MaxLength(FreshCart.Common.Constants.CartPolicy.MaximumSelectedProducts, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public IReadOnlyList<DTOs.Orders.CheckoutItemSubstitutionPreferenceInput> SubstitutionPreferences { get; set; } = Array.Empty<DTOs.Orders.CheckoutItemSubstitutionPreferenceInput>();

    [MaxLength(ValidationLimits.OrdersCheckoutCouponCodeMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? CouponCode { get; set; }

    public byte PaymentMethod { get; set; }
}
