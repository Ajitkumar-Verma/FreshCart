using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Dto.Orders;
public sealed class DisputeInput
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    [StringLength(DisputeLimits.MaximumReasonLength, MinimumLength = DisputeLimits.MinimumReasonLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string Reason { get; set; } = string.Empty;
}
