using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Marketplace;

/// <summary>Dedicated input contract for ShopRequest.</summary>
public sealed class CreateShopRequest
{
    [Required, MaxLength(160)]
    public string Name { get; set; } = string.Empty;

    [Required, RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$"), MaxLength(180)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? Description { get; set; }
}
