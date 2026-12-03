namespace FreshCart.Common.Marketplace;

public sealed class ShopMemberCandidate
{
    public Guid UserId { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}
