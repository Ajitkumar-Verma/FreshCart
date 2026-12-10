using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for ReturnPolicy.</summary>
public sealed class ReturnPolicyResponse
{
    public bool CanEdit { get; set; }

    public Guid ShopId { get; set; }

    public bool Enabled { get; set; }

    [Range(0, 365, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public int WindowDays { get; set; }

    [MaxLength(1000, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string Instructions { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string Rules { get; set; } = string.Empty;

    public IReadOnlyList<Guid> ProductIds { get; set; } = Array.Empty<Guid>();
}
