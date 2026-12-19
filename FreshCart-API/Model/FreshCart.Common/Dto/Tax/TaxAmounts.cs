namespace FreshCart.Common.Dto.Tax;

/// <summary>Dedicated dto contract for TaxAmounts.</summary>
public sealed class TaxAmounts
{
    public decimal TaxableAmount { get; set; }

    public decimal CgstAmount { get; set; }

    public decimal SgstAmount { get; set; }

    public decimal UtgstAmount { get; set; }

    public decimal IgstAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal GrossAmount { get; set; }
}
