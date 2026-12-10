using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Catalog;

/// <summary>Dedicated input contract for ProductImageRequest.</summary>
public sealed class CreateProductImageRequest
{
    [Required, Url, MaxLength(2048)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(250, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? AltText { get; set; }

    [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public int SortOrder { get; set; }
}
