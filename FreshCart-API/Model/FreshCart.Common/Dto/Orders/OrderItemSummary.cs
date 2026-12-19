namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for OrderItemSummary.</summary>
public sealed class OrderItemSummary
{
    public Guid Id { get; set; }

    public Guid? ProductVariantId { get; set; }

    public Guid? ProductId { get; set; }

    public string? ImageUrl { get; set; }

    public string? Origin { get; set; }

    public string? Season { get; set; }

    public string? Grade { get; set; }

    public DateTime? PackedOn { get; set; }

    public string? StorageInstructions { get; set; }

    public string? CertificationName { get; set; }

    public string? CertificationReference { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string UnitName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }

    public byte SubstitutionPreference { get; set; }

    public decimal? MaximumSubstituteUnitPrice { get; set; }
}
