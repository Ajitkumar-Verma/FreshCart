namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Route values accepted by Orders.Cancel.</summary>
public sealed class CancelOrderRequest
{
    public Guid OrderId { get; set; }
}
