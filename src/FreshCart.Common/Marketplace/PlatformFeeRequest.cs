using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Marketplace;

public sealed class PlatformFeeRequest
{
    [Range(PlatformFeeLimits.MinimumPercent, PlatformFeeLimits.MaximumPercent)]
    public decimal PlatformFeePercent { get; set; }
}
