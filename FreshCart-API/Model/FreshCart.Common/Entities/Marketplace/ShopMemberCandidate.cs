using FreshCart.Common.Entities.Paging;

namespace FreshCart.Common.Entities.Marketplace;
public sealed class ShopMemberCandidate : PagedRecord
{
    public string ApplicationRoles { get; set; } = string.Empty;

    public bool CanUseShopDesk { get; set; }

    public Guid UserId { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}
