using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Contracts;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Get.Catalog;

/// <summary>Dedicated input contract for ProductPageRequest.</summary>
public sealed class SearchProductsRequest
{
    [Range(ValidationLimits.CatalogProductPagePageMinimum, PagingPolicy.MaximumPage, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int Page { get; set; } = ContractDefaults.InitialPage;

    [Range(ValidationLimits.CatalogProductPagePageSizeMinimum, PagingPolicy.MaximumSize, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int PageSize { get; set; } = PagingPolicy.DefaultSize;

    [MaxLength(PagingPolicy.MaximumQueryLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Query { get; set; }

    public Guid? ShopId { get; set; }

    public Guid? CategoryId { get; set; }

    [Range(typeof(decimal), ValidationLimits.CatalogProductPageMinimumPriceMinimum, ValidationLimits.CatalogProductPageMinimumPriceMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal? MinimumPrice { get; set; }

    [Range(typeof(decimal), ValidationLimits.CatalogProductPageMaximumPriceMinimum, ValidationLimits.CatalogProductPageMaximumPriceMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal? MaximumPrice { get; set; }

    public bool AvailableOnly { get; set; }
}
