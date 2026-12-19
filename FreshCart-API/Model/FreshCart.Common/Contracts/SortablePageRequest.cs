using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Contracts;
/// <summary>A page request that also carries a sort key and direction; the service checks the key against the list's own allowed keys.</summary>
public class SortablePageRequest : PageRequest
{
    [MaxLength(PagingPolicy.MaximumSortLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Sort { get; set; }

    [RegularExpression(ValidationPatterns.SortDirectionPattern, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.RegularExpression)]
    public string? Direction { get; set; }
}
