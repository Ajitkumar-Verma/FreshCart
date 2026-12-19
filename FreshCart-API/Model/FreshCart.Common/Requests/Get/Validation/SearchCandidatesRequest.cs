using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Get.Validation;

/// <summary>Dedicated input contract for LookupRequest.</summary>
public sealed class SearchCandidatesRequest
{
    [StringLength(LookupPolicy.MaximumQueryLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string? Query { get; set; } = string.Empty;
}
