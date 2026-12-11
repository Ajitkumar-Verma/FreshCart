using ResponseDTOs = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Tax;

/// <summary>Dedicated response contract for CheckoutTaxSummary.</summary>
public sealed class CheckoutTaxSummaryResponse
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

    public IReadOnlyList<ResponseDTOs.Get.Tax.ShipmentTaxSummaryResponse> Shipments { get; set; } = Array.Empty<ResponseDTOs.Get.Tax.ShipmentTaxSummaryResponse>();
}
