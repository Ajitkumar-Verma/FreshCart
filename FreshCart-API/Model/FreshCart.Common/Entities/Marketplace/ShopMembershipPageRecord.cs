using FreshCart.Common.Entities.Paging;

namespace FreshCart.Common.Entities.Marketplace;
public sealed class ShopMembershipPageRecord : PagedRecord
{
    public Guid Id { get; set; }

    public Guid ShopId { get; set; }

    public string ApplicationRoles { get; set; } = string.Empty;

    public bool CanUseShopDesk { get; set; }

    public Guid UserId { get; set; }

    public string UserDisplayName { get; set; } = string.Empty;

    public string UserEmail { get; set; } = string.Empty;

    public string RoleName { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
