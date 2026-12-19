using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Contracts;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Get.Catalog;

/// <summary>Query string of the storefront product page: page, pageSize, query, sort (name, shop, category, price, createdOn), direction (asc, desc) and the catalog filters.</summary>
public sealed class SearchProductsRequest : SortablePageRequest
{
    public Guid? ShopId { get; set; }

    public Guid? CategoryId { get; set; }

    [Range(typeof(decimal), ValidationLimits.CatalogProductPageMinimumPriceMinimum, ValidationLimits.CatalogProductPageMinimumPriceMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal? MinimumPrice { get; set; }

    [Range(typeof(decimal), ValidationLimits.CatalogProductPageMaximumPriceMinimum, ValidationLimits.CatalogProductPageMaximumPriceMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal? MaximumPrice { get; set; }

    public bool AvailableOnly { get; set; }
}
