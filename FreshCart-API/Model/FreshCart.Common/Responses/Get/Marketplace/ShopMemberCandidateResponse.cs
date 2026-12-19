namespace FreshCart.Common.Responses.Get.Marketplace;

/// <summary>Dedicated response contract for ShopMemberCandidate.</summary>
public sealed class ShopMemberCandidateResponse
{
    public string ApplicationRoles { get; set; } = string.Empty;

    public bool CanUseShopDesk { get; set; }

    public Guid UserId { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}
