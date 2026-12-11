using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Reviews;
public sealed class ReviewReportResolutionInput
{
    [Range(ReviewReportStatuses.Resolved, ReviewReportStatuses.Dismissed, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte Status { get; set; }

    [StringLength(ReviewReportLimits.MaximumResolutionLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string? Resolution { get; set; }
}
