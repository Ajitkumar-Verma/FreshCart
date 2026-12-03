using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Validation;

public sealed class LookupRequest
{
    [StringLength(LookupPolicy.MaximumQueryLength)]
    public string? Query { get; set; } = string.Empty;
}
