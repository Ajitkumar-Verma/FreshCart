using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Orders;

public sealed class DisputeRequest
{
    [Required]
    [StringLength(DisputeLimits.MaximumReasonLength, MinimumLength = DisputeLimits.MinimumReasonLength)]
    public string Reason { get; set; } = string.Empty;
}
