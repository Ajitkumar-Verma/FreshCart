namespace FreshCart.Common.Responses.Get.Tax;

/// <summary>Dedicated response contract for OrderTaxLine.</summary>
public sealed class OrderTaxLineResponse
{
    public decimal TaxableAmount { get; set; }

    public decimal CgstAmount { get; set; }

    public decimal SgstAmount { get; set; }

    public decimal UtgstAmount { get; set; }

    public decimal IgstAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal GrossAmount { get; set; }

    public Guid? ProductVariantId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? HsnCode { get; set; }

    public decimal GstRate { get; set; }

    public bool IsConfigured { get; set; }
}
