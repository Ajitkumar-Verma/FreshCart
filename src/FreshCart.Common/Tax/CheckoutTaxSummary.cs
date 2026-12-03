
namespace FreshCart.Common.Tax;

public sealed class CheckoutTaxSummary : TaxAmounts
{
    public bool IsConfigured { get; set; }

    public bool PricesIncludeTax { get; set; } = true;

    public IReadOnlyList<ShipmentTaxSummary> Shipments { get; set; } = Array.Empty<ShipmentTaxSummary>();
}
