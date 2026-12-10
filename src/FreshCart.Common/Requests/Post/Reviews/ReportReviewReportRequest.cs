using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Post.Reviews;

/// <summary>Dedicated input contract for ReviewReportRequest.</summary>
public sealed class ReportReviewReportRequest
{
    [Required(ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Required)]
    [StringLength(ReviewReportLimits.MaximumReasonLength, MinimumLength = ReviewReportLimits.MinimumReasonLength, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.StringLength)]
    public string Reason { get; set; } = string.Empty;
}
