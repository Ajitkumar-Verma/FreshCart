namespace FreshCart.Common.Dto.Orders;

/// <summary>Application input for Orders.Reorder.</summary>
public sealed class OrderReorderInput
{
    public Guid OrderId { get; set; }
}
