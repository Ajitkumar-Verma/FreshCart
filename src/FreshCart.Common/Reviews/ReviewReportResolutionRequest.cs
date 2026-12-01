using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Reviews;

public sealed class ReviewReportResolutionRequest
{
    [Range(ReviewReportStatuses.Resolved, ReviewReportStatuses.Dismissed)]
    public byte Status { get; set; }

    [StringLength(ReviewReportLimits.MaximumResolutionLength)]
    public string? Resolution { get; set; }
}
