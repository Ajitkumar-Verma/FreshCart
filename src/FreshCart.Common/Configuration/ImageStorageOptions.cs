namespace FreshCart.Common.Configuration;
public sealed class ImageStorageOptions
{
    public const string SectionName = "ImageStorage";
    public string Directory { get; set; } = "App_Data/ProductImages";

    public long MaximumBytes { get; set; } = 5 * 1024 * 1024;
}
