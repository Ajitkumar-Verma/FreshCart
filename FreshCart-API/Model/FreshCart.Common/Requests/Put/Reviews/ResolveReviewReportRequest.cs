using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Reviews;

/// <summary>Dedicated input contract for ReviewReportResolutionRequest.</summary>
public sealed class ResolveReviewReportRequest
{
    [Range(ReviewReportStatuses.Resolved, ReviewReportStatuses.Dismissed, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte Status { get; set; }

    [StringLength(ReviewReportLimits.MaximumResolutionLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string? Resolution { get; set; }
}
