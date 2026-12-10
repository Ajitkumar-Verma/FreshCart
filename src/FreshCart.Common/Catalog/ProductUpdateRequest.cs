using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Catalog;

public sealed class ProductUpdateRequest
{
    [Required]
    public Guid CategoryId { get; set; }

    [Required, MaxLength(180)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(120)]
    public string? Origin { get; set; }

    [MaxLength(80)]
    public string? Season { get; set; }

    [MaxLength(80)]
    public string? Grade { get; set; }

    public DateTime? PackedOn { get; set; }

    [MaxLength(500)]
    public string? StorageInstructions { get; set; }

    [MaxLength(120)]
    public string? CertificationName { get; set; }

    [MaxLength(160)]
    public string? CertificationReference { get; set; }

    public bool IsActive { get; set; } = true;
}
