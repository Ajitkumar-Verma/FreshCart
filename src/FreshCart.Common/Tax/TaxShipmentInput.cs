
namespace FreshCart.Common.Tax;

public class TaxShipmentInput
{
    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }

    public decimal DeliveryFee { get; set; }

    public IReadOnlyList<FreshCart.Common.Shopping.CartItem> Items { get; set; } = Array.Empty<FreshCart.Common.Shopping.CartItem>();
}
