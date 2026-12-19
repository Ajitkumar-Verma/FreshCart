using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Marketplace;

/// <summary>Dedicated input contract for ShopMembershipRequest.</summary>
public sealed class UpdateShopMembershipRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public Guid UserId { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.MarketplaceShopMembershipRoleNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string RoleName { get; set; } = string.Empty;
}
