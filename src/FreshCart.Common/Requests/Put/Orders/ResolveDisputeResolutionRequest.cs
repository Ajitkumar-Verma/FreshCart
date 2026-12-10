using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Orders;

/// <summary>Dedicated input contract for DisputeResolutionRequest.</summary>
public sealed class ResolveDisputeResolutionRequest
{
    [Range(DisputeStatuses.UnderReview, DisputeStatuses.Rejected, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public byte Status { get; set; }

    [StringLength(DisputeLimits.MaximumResolutionLength, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.StringLength)]
    public string? Resolution { get; set; }
}
