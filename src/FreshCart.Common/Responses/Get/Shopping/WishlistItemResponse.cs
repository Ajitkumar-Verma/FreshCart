namespace FreshCart.Common.Responses.Get.Shopping;

/// <summary>Dedicated response contract for WishlistItem.</summary>
public sealed class WishlistItemResponse
{
    public bool IsAvailable { get; set; }

    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public Guid? ProductVariantId { get; set; }

    public decimal Quantity { get; set; } = ContractDefaults.InitialItemQuantity;

    public string ProductName { get; set; } = string.Empty;

    public Guid ShopId { get; set; }

    public decimal Price { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;
}
