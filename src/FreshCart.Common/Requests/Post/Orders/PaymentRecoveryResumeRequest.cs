namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Route values accepted by PaymentRecovery.Resume.</summary>
public sealed class PaymentRecoveryResumeRequest
{
    public Guid OrderId { get; set; }
}
