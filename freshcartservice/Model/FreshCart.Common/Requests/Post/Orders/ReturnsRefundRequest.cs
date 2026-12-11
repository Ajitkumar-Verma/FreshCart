namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Route values accepted by Returns.Refund.</summary>
public sealed class ReturnsRefundRequest
{
    public Guid OrderId { get; set; }

    public Guid ReturnId { get; set; }
}
