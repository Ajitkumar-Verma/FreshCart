using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Marketplace;

/// <summary>Dedicated input contract for ShopMembershipRequest.</summary>
public sealed class UpdateShopMembershipRequest
{
    [Required(ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Required)]
    public Guid UserId { get; set; }

    [Required, MaxLength(40)]
    public string RoleName { get; set; } = string.Empty;
}
