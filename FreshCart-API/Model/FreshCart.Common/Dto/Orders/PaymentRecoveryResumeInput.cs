namespace FreshCart.Common.Dto.Orders;

/// <summary>Application input for PaymentRecovery.Resume.</summary>
public sealed class PaymentRecoveryResumeInput
{
    public Guid OrderId { get; set; }
}
