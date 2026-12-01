using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Orders;

public sealed class DisputeResolutionRequest
{
    [Range(DisputeStatuses.UnderReview, DisputeStatuses.Rejected)]
    public byte Status { get; set; }

    [StringLength(DisputeLimits.MaximumResolutionLength)]
    public string? Resolution { get; set; }
}
