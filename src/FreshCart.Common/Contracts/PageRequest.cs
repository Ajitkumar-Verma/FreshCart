using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;
namespace FreshCart.Common.Contracts;
public class PageRequest
{
    [Range(1, PagingPolicy.MaximumPage)]
    public int Page { get; set; } = 1;

    [Range(1, PagingPolicy.MaximumSize)]
    public int PageSize { get; set; } = PagingPolicy.DefaultSize;

    [MaxLength(PagingPolicy.MaximumQueryLength)]
    public string? Query { get; set; }
}
