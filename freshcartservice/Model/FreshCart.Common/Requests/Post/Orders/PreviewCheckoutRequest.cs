using PostDTOs = FreshCart.Common.Requests.Post;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Dedicated input contract for CheckoutRequest.</summary>
public sealed class PreviewCheckoutRequest
{
    [Range(ValidationLimits.OrdersCheckoutRewardPointsMinimum, ValidationLimits.OrdersCheckoutRewardPointsMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int RewardPoints { get; set; }

    public Guid? RequestId { get; set; }

    [MaxLength(FreshCart.Common.Constants.CartPolicy.MaximumSelectedProducts, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public IReadOnlyList<Guid>? SelectedProductVariantIds { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public Guid AddressId { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public IReadOnlyList<PostDTOs.Orders.PreviewCheckoutShopRequest> Shops { get; set; } = Array.Empty<PostDTOs.Orders.PreviewCheckoutShopRequest>();

    [MaxLength(FreshCart.Common.Constants.CartPolicy.MaximumSelectedProducts, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public IReadOnlyList<PostDTOs.Orders.PreviewSubstitutionPreferenceRequest> SubstitutionPreferences { get; set; } = Array.Empty<PostDTOs.Orders.PreviewSubstitutionPreferenceRequest>();

    [MaxLength(ValidationLimits.OrdersCheckoutCouponCodeMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? CouponCode { get; set; }

    public byte PaymentMethod { get; set; }
}
