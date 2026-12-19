namespace FreshCart.Common.Dto.Catalog;

/// <summary>Dedicated dto contract for ProductImage.</summary>
public sealed class ProductImage
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public string? AltText { get; set; }

    public int SortOrder { get; set; }
}
