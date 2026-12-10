using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Contracts;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Get.Catalog;

/// <summary>Dedicated input contract for ProductPageRequest.</summary>
public sealed class ProductsProductPageRequest
{
    [Range(1, PagingPolicy.MaximumPage, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public int Page { get; set; } = 1;

    [Range(1, PagingPolicy.MaximumSize, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public int PageSize { get; set; } = PagingPolicy.DefaultSize;

    [MaxLength(PagingPolicy.MaximumQueryLength, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? Query { get; set; }

    public Guid? ShopId { get; set; }

    public Guid? CategoryId { get; set; }

    [Range(typeof(decimal), "0", "99999999.99", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal? MinimumPrice { get; set; }

    [Range(typeof(decimal), "0", "99999999.99", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal? MaximumPrice { get; set; }

    public bool AvailableOnly { get; set; }
}
