using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Validation;
public sealed class LookupRequest
{
    [StringLength(LookupPolicy.MaximumQueryLength, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.StringLength)]
    public string? Query { get; set; } = string.Empty;
}
