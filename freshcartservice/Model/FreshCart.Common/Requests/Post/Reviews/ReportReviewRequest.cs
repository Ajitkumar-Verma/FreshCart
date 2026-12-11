using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Post.Reviews;

/// <summary>Dedicated input contract for ReviewReportRequest.</summary>
public sealed class ReportReviewRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    [StringLength(ReviewReportLimits.MaximumReasonLength, MinimumLength = ReviewReportLimits.MinimumReasonLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string Reason { get; set; } = string.Empty;
}
