using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Contracts;
public class PageRequest
{
    [Range(1, PagingPolicy.MaximumPage, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public int Page { get; set; } = 1;

    [Range(1, PagingPolicy.MaximumSize, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public int PageSize { get; set; } = PagingPolicy.DefaultSize;

    [MaxLength(PagingPolicy.MaximumQueryLength, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? Query { get; set; }
}
