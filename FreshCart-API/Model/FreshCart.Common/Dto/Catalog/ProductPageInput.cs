using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Catalog;
public sealed class ProductPageInput : SortablePageRequest
{
    public Guid? ShopId { get; set; }

    public Guid? CategoryId { get; set; }

    [Range(typeof(decimal), ValidationLimits.CatalogProductPageMinimumPriceMinimum, ValidationLimits.CatalogProductPageMinimumPriceMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal? MinimumPrice { get; set; }

    [Range(typeof(decimal), ValidationLimits.CatalogProductPageMaximumPriceMinimum, ValidationLimits.CatalogProductPageMaximumPriceMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal? MaximumPrice { get; set; }

    public bool AvailableOnly { get; set; }
}
