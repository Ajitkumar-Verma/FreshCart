using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Catalog;
public sealed class ProductPageInput : PageRequest
{
    public Guid? ShopId { get; set; }

    public Guid? CategoryId { get; set; }

    [Range(typeof(decimal), "0", "99999999.99", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal? MinimumPrice { get; set; }

    [Range(typeof(decimal), "0", "99999999.99", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal? MaximumPrice { get; set; }

    public bool AvailableOnly { get; set; }
}
