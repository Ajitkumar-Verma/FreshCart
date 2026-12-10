using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Dto.Tax;
public class TaxShipmentInput
{
    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }

    public decimal DeliveryFee { get; set; }

    public IReadOnlyList<Entities.Shopping.CartItem> Items { get; set; } = Array.Empty<Entities.Shopping.CartItem>();
}
