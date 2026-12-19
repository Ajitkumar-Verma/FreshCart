using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Dto.Reviews;
public sealed class ReviewReportInput
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    [StringLength(ReviewReportLimits.MaximumReasonLength, MinimumLength = ReviewReportLimits.MinimumReasonLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string Reason { get; set; } = string.Empty;
}
