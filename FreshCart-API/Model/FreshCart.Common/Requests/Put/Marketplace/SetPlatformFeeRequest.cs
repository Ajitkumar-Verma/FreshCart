using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Marketplace;

/// <summary>Dedicated input contract for PlatformFeeRequest.</summary>
public sealed class SetPlatformFeeRequest
{
    [Range(PlatformFeeLimits.MinimumPercent, PlatformFeeLimits.MaximumPercent, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public decimal PlatformFeePercent { get; set; }
}
