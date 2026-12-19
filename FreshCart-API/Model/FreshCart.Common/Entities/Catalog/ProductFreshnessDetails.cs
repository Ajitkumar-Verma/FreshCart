namespace FreshCart.Common.Entities.Catalog;
public sealed class ProductFreshnessDetails
{
    public string? Origin { get; set; }

    public string? Season { get; set; }

    public string? Grade { get; set; }

    public DateTime? PackedOn { get; set; }

    public string? StorageInstructions { get; set; }

    public string? CertificationName { get; set; }

    public string? CertificationReference { get; set; }
}
