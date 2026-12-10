using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Get.Validation;

/// <summary>Dedicated input contract for LookupRequest.</summary>
public sealed class SearchCandidatesLookupRequest
{
    [StringLength(LookupPolicy.MaximumQueryLength, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.StringLength)]
    public string? Query { get; set; } = string.Empty;
}
