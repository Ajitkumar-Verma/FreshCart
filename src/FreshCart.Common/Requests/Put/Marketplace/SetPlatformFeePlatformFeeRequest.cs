using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Marketplace;

/// <summary>Dedicated input contract for PlatformFeeRequest.</summary>
public sealed class SetPlatformFeePlatformFeeRequest
{
    [Range(PlatformFeeLimits.MinimumPercent, PlatformFeeLimits.MaximumPercent, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal PlatformFeePercent { get; set; }
}
