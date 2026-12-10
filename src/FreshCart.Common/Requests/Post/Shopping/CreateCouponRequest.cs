using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Shopping;

/// <summary>Dedicated input contract for CouponRequest.</summary>
public sealed class CreateCouponRequest
{
    public Guid? ShopId { get; set; }

    [Required, MaxLength(40)]
    public string Code { get; set; } = string.Empty;

    [Range(0, 1, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public byte DiscountType { get; set; }

    [Range(typeof(decimal), "0.01", "999999999", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal DiscountValue { get; set; }

    [Range(typeof(decimal), "0", "999999999", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal MinimumOrder { get; set; }

    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public int? UsageLimit { get; set; }

    public bool IsActive { get; set; } = true;
}
