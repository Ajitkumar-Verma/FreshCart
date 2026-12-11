using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Shopping;

/// <summary>Dedicated input contract for CouponRequest.</summary>
public sealed class CreateCouponRequest
{
    public Guid? ShopId { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.ShoppingCouponCodeMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Code { get; set; } = string.Empty;

    [Range(ValidationLimits.ShoppingCouponDiscountTypeMinimum, ValidationLimits.ShoppingCouponDiscountTypeMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte DiscountType { get; set; }

    [Range(typeof(decimal), ValidationLimits.ShoppingCouponDiscountValueMinimum, ValidationLimits.ShoppingCouponDiscountValueMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal DiscountValue { get; set; }

    [Range(typeof(decimal), ValidationLimits.ShoppingCouponMinimumOrderMinimum, ValidationLimits.ShoppingCouponMinimumOrderMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal MinimumOrder { get; set; }

    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    [Range(ValidationLimits.ShoppingCouponUsageLimitMinimum, int.MaxValue, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int? UsageLimit { get; set; }

    public bool IsActive { get; set; } = true;
}
