using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Tax;
public sealed class CheckoutTaxSummary : Entities.Tax.TaxAmounts
{
    public bool IsConfigured { get; set; }

    public bool PricesIncludeTax { get; set; } = true;

    public IReadOnlyList<Entities.Tax.ShipmentTaxSummary> Shipments { get; set; } = Array.Empty<Entities.Tax.ShipmentTaxSummary>();
}
