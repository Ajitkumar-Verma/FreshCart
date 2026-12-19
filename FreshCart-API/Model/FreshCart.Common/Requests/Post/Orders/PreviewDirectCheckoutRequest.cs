using PostDTOs = FreshCart.Common.Requests.Post;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Dedicated input contract for DirectCheckoutRequest.</summary>
public sealed class PreviewDirectCheckoutRequest
{
    [Range(ValidationLimits.OrdersDirectCheckoutRewardPointsMinimum, ValidationLimits.OrdersDirectCheckoutRewardPointsMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int RewardPoints { get; set; }

    public Guid? RequestId { get; set; }

    [MaxLength(FreshCart.Common.Constants.CartPolicy.MaximumSelectedProducts, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public IReadOnlyList<Guid>? SelectedProductVariantIds { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public Guid AddressId { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public IReadOnlyList<PostDTOs.Orders.PreviewDirectCheckoutShopRequest> Shops { get; set; } = Array.Empty<PostDTOs.Orders.PreviewDirectCheckoutShopRequest>();

    [MaxLength(FreshCart.Common.Constants.CartPolicy.MaximumSelectedProducts, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public IReadOnlyList<PostDTOs.Orders.PreviewDirectSubstitutionPreferenceRequest> SubstitutionPreferences { get; set; } = Array.Empty<PostDTOs.Orders.PreviewDirectSubstitutionPreferenceRequest>();

    [MaxLength(ValidationLimits.OrdersDirectCheckoutCouponCodeMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? CouponCode { get; set; }

    public byte PaymentMethod { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public PostDTOs.Orders.PreviewDirectCheckoutItemRequest Item { get; set; } = new();
}
