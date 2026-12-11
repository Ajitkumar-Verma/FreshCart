using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Tax;
public sealed class ProductTaxSettings : Entities.Tax.ProductTaxConfiguration
{
    public Guid ProductId { get; set; }

    public bool IsConfigured { get; set; }
}
