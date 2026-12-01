using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Reviews;

public sealed class ReviewReportRequest
{
    [Required]
    [StringLength(ReviewReportLimits.MaximumReasonLength, MinimumLength = ReviewReportLimits.MinimumReasonLength)]
    public string Reason { get; set; } = string.Empty;
}
