using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Reviews;

/// <summary>Dedicated input contract for ReviewReportResolutionRequest.</summary>
public sealed class ResolveReviewReportResolutionRequest
{
    [Range(ReviewReportStatuses.Resolved, ReviewReportStatuses.Dismissed, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public byte Status { get; set; }

    [StringLength(ReviewReportLimits.MaximumResolutionLength, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.StringLength)]
    public string? Resolution { get; set; }
}
