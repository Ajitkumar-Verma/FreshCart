using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Validation;
public sealed class LookupInput
{
    [StringLength(LookupPolicy.MaximumQueryLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string? Query { get; set; } = string.Empty;
}
