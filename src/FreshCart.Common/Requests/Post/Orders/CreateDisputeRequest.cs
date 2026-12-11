using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Dedicated input contract for DisputeRequest.</summary>
public sealed class CreateDisputeRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    [StringLength(DisputeLimits.MaximumReasonLength, MinimumLength = DisputeLimits.MinimumReasonLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string Reason { get; set; } = string.Empty;
}
