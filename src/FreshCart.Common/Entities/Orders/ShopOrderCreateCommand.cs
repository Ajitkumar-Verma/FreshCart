namespace FreshCart.Common.Entities.Orders;
public sealed class ShopOrderCreateCommand
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }

    public Guid DeliverySlotId { get; set; }

    public DateOnly DeliveryDate { get; set; }

    public decimal DeliveryFee { get; set; }

    public string? DeliveryInstructions { get; set; }
}
