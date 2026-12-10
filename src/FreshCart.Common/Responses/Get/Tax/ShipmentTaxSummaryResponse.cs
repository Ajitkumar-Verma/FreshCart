using Responses = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Tax;

/// <summary>Dedicated response contract for ShipmentTaxSummary.</summary>
public sealed class ShipmentTaxSummaryResponse
{
    public decimal TaxableAmount { get; set; }

    public decimal CgstAmount { get; set; }

    public decimal SgstAmount { get; set; }

    public decimal UtgstAmount { get; set; }

    public decimal IgstAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal GrossAmount { get; set; }

    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }

    public string? Gstin { get; set; }

    public string? SellerStateCode { get; set; }

    public string? SupplyStateCode { get; set; }

    public string? SellerStateName { get; set; }

    public string? SupplyStateName { get; set; }

    public bool IsConfigured { get; set; }

    public IReadOnlyList<Responses.Get.Tax.OrderTaxLineResponse> Items { get; set; } = Array.Empty<Responses.Get.Tax.OrderTaxLineResponse>();

    public Responses.Get.Tax.OrderTaxLineResponse Delivery { get; set; } = new();
}
