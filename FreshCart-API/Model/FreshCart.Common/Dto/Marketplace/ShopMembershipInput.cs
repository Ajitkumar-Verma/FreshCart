using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Marketplace;
public sealed class ShopMembershipInput
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public Guid UserId { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.MarketplaceShopMembershipRoleNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string RoleName { get; set; } = string.Empty;
}
