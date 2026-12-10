using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Validation;
public sealed class LookupInput
{
    [StringLength(LookupPolicy.MaximumQueryLength, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.StringLength)]
    public string? Query { get; set; } = string.Empty;
}
