namespace FreshCart.Common.Dto.Catalog;

/// <summary>A product image file with its gallery details, carried from the controller to the service.</summary>
public sealed class ProductImageUpload
{
    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public byte[] Content { get; set; } = Array.Empty<byte>();

    public string? AltText { get; set; }

    public int SortOrder { get; set; }
}
