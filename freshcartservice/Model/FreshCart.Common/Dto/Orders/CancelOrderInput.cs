namespace FreshCart.Common.Dto.Orders;

/// <summary>Application input for Orders.Cancel.</summary>
public sealed class CancelOrderInput
{
    public Guid OrderId { get; set; }
}
