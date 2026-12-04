using System.ComponentModel.DataAnnotations;
namespace FreshCart.Common.Orders;

public sealed class ReturnPolicy
{
    public bool CanEdit { get; set; }

    public Guid ShopId { get; set; }

    public bool Enabled { get; set; }

    [Range(0, 365)]
    public int WindowDays { get; set; }

    [MaxLength(1000)]
    public string Instructions { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Rules { get; set; } = string.Empty;

    public IReadOnlyList<Guid> ProductIds { get; set; } = Array.Empty<Guid>();
}
