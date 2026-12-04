
namespace FreshCart.Common.Tax;

public sealed class ShipmentTaxSummary : TaxAmounts
{
    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }

    public string? Gstin { get; set; }

    public string? SellerStateCode { get; set; }

    public string? SupplyStateCode { get; set; }

    public string? SellerStateName { get; set; }

    public string? SupplyStateName { get; set; }

    public bool IsConfigured { get; set; }

    public IReadOnlyList<OrderTaxLine> Items { get; set; } = Array.Empty<OrderTaxLine>();

    public OrderTaxLine Delivery { get; set; } = new();
}
