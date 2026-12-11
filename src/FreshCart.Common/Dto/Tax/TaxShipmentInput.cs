using DTOs = FreshCart.Common.Dto;
namespace FreshCart.Common.Dto.Tax;
public class TaxShipmentInput
{
    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }

    public decimal DeliveryFee { get; set; }

    public IReadOnlyList<DTOs.Shopping.CartItem> Items { get; set; } = Array.Empty<DTOs.Shopping.CartItem>();
}
