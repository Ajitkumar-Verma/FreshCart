using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Tax;
public sealed class OrderTaxLine : Entities.Tax.TaxAmounts
{
    public Guid? ProductVariantId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? HsnCode { get; set; }

    public decimal GstRate { get; set; }

    public bool IsConfigured { get; set; }
}
