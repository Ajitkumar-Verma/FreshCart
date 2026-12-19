namespace FreshCart.Common.Dto.Orders;

/// <summary>Application input for Returns.Refund.</summary>
public sealed class ReturnsRefundInput
{
    public Guid OrderId { get; set; }

    public Guid ReturnId { get; set; }
}
