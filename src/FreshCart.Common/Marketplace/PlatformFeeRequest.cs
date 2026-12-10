using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Marketplace;
public sealed class PlatformFeeRequest
{
    [Range(PlatformFeeLimits.MinimumPercent, PlatformFeeLimits.MaximumPercent, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal PlatformFeePercent { get; set; }
}
