
namespace FreshCart.Common.Tax;

public sealed class ProductTaxSettings : ProductTaxRequest
{
    public Guid ProductId { get; set; }

    public bool IsConfigured { get; set; }
}
