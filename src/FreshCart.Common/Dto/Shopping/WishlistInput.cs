using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Shopping;
public sealed class WishlistInput
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}
