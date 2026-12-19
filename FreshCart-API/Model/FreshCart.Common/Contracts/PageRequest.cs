using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Contracts;
public class PageRequest
{
    [Range(ValidationLimits.ContractsPagePageMinimum, PagingPolicy.MaximumPage, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int Page { get; set; } = ContractDefaults.InitialPage;

    [Range(ValidationLimits.ContractsPagePageSizeMinimum, PagingPolicy.MaximumSize, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int PageSize { get; set; } = PagingPolicy.DefaultSize;

    [MaxLength(PagingPolicy.MaximumQueryLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Query { get; set; }
}
