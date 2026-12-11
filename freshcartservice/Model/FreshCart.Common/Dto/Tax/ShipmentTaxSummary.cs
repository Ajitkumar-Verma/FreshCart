using DTOs = FreshCart.Common.Dto;
namespace FreshCart.Common.Dto.Tax;

/// <summary>Dedicated dto contract for ShipmentTaxSummary.</summary>
public sealed class ShipmentTaxSummary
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

    public IReadOnlyList<DTOs.Tax.OrderTaxLine> Items { get; set; } = Array.Empty<DTOs.Tax.OrderTaxLine>();

    public DTOs.Tax.OrderTaxLine Delivery { get; set; } = new();
}
