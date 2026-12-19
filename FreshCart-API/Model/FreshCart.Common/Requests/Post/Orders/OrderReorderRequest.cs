namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Route values accepted by Orders.Reorder.</summary>
public sealed class OrderReorderRequest
{
    public Guid OrderId { get; set; }
}
