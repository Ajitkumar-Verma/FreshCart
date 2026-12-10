using RequestModels = FreshCart.Common.Requests;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Dedicated input contract for DirectCheckoutRequest.</summary>
public sealed class CheckoutDirectDirectCheckoutRequest
{
    [Range(0, 1000000000, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public int RewardPoints { get; set; }

    public Guid? RequestId { get; set; }

    [MaxLength(FreshCart.Common.Constants.CartPolicy.MaximumSelectedProducts, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public IReadOnlyList<Guid>? SelectedProductVariantIds { get; set; }

    [Required(ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Required)]
    public Guid AddressId { get; set; }

    [Required(ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Required)]
    public IReadOnlyList<RequestModels.Post.Orders.CheckoutDirectDirectCheckoutShopCheckoutSelectionRequest> Shops { get; set; } = Array.Empty<RequestModels.Post.Orders.CheckoutDirectDirectCheckoutShopCheckoutSelectionRequest>();

    [MaxLength(FreshCart.Common.Constants.CartPolicy.MaximumSelectedProducts, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public IReadOnlyList<RequestModels.Post.Orders.CheckoutDirectDirectCheckoutCheckoutItemSubstitutionPreferenceRequest> SubstitutionPreferences { get; set; } = Array.Empty<RequestModels.Post.Orders.CheckoutDirectDirectCheckoutCheckoutItemSubstitutionPreferenceRequest>();

    [MaxLength(40, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? CouponCode { get; set; }

    public byte PaymentMethod { get; set; }

    [Required(ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Required)]
    public RequestModels.Post.Orders.CheckoutDirectDirectCheckoutDirectPurchaseRequest Item { get; set; } = new();
}
