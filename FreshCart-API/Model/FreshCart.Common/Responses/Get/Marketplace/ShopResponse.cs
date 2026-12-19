namespace FreshCart.Common.Responses.Get.Marketplace;

/// <summary>Dedicated response contract for Shop.</summary>
public sealed class ShopResponse
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Guid OwnerUserId { get; set; }

    public byte Status { get; set; }

    public decimal PlatformFeePercent { get; set; }
}
