namespace FreshCart.Common.Responses.Get.Catalog;

/// <summary>Dedicated response contract for ProductImage.</summary>
public sealed class ProductImageResponse
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public string? AltText { get; set; }

    public int SortOrder { get; set; }
}
