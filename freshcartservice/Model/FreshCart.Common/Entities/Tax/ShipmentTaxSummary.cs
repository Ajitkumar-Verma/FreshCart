using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Tax;
public sealed class ShipmentTaxSummary : Entities.Tax.TaxAmounts
{
    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }

    public string? Gstin { get; set; }

    public string? SellerStateCode { get; set; }

    public string? SupplyStateCode { get; set; }

    public string? SellerStateName { get; set; }

    public string? SupplyStateName { get; set; }

    public bool IsConfigured { get; set; }

    public IReadOnlyList<Entities.Tax.OrderTaxLine> Items { get; set; } = Array.Empty<Entities.Tax.OrderTaxLine>();

    public Entities.Tax.OrderTaxLine Delivery { get; set; } = new();
}
