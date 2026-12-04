using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Contracts;
namespace FreshCart.Common.Catalog;
public sealed class ProductPageRequest : PageRequest
{
    public Guid? ShopId { get; set; }
    public Guid? CategoryId { get; set; }

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal? MinimumPrice { get; set; }

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal? MaximumPrice { get; set; }

    public bool AvailableOnly { get; set; }
}
