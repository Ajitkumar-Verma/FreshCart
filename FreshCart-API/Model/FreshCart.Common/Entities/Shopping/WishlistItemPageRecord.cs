using FreshCart.Common.Entities.Paging;

namespace FreshCart.Common.Entities.Shopping;
public sealed class WishlistItemPageRecord : PagedRecord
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
