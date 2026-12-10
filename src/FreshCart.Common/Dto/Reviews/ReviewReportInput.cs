using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Dto.Reviews;
public sealed class ReviewReportInput
{
    [Required(ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Required)]
    [StringLength(ReviewReportLimits.MaximumReasonLength, MinimumLength = ReviewReportLimits.MinimumReasonLength, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.StringLength)]
    public string Reason { get; set; } = string.Empty;
}
