using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Marketplace;
public sealed class PlatformFeeInput
{
    [Range(PlatformFeeLimits.MinimumPercent, PlatformFeeLimits.MaximumPercent, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public decimal PlatformFeePercent { get; set; }
}
