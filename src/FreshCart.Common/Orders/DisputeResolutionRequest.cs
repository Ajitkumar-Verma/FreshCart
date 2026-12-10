using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Orders;
public sealed class DisputeResolutionRequest
{
    [Range(DisputeStatuses.UnderReview, DisputeStatuses.Rejected, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public byte Status { get; set; }

    [StringLength(DisputeLimits.MaximumResolutionLength, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.StringLength)]
    public string? Resolution { get; set; }
}
