using DTOs = FreshCart.Common.Dto;
namespace FreshCart.Common.Dto.Tax;

/// <summary>Dedicated dto contract for CheckoutTaxSummary.</summary>
public sealed class CheckoutTaxSummary
{
    public decimal TaxableAmount { get; set; }

    public decimal CgstAmount { get; set; }

    public decimal SgstAmount { get; set; }

    public decimal UtgstAmount { get; set; }

    public decimal IgstAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal GrossAmount { get; set; }

    public bool IsConfigured { get; set; }

    public bool PricesIncludeTax { get; set; } = true;

    public IReadOnlyList<DTOs.Tax.ShipmentTaxSummary> Shipments { get; set; } = Array.Empty<DTOs.Tax.ShipmentTaxSummary>();
}
