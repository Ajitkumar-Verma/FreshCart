namespace FreshCart.Common.Configuration;
public sealed class ImageStorageOptions
{
    public const string SectionName = "ImageStorage";
    public string Directory { get; set; } = ConfigurationDefaults.ProductImageDirectory;

    public long MaximumBytes { get; set; } = ConfigurationDefaults.MaximumProductImageBytes;
}
