using FreshCart.Common.Orders;

namespace FreshCart.IService.Orders;

public interface IPaymentRecoveryService
{
    /// <summary>Reconciles and returns an owned active pending order for continuing its existing gateway payment without creating another order.</summary>
    Task<OrderSummary> ResumeAsync(Guid orderId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Verifies the signed checkout callback and authoritative captured payment before applying one financial transition.</summary>
    Task<PaymentRecord> VerifyAsync(Guid orderId, RazorpayVerificationRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Validates raw provider events and records each supported signed event transactionally without regressing completed financial states.</summary>
    Task ProcessWebhookAsync(byte[] body, string signature, string eventId, CancellationToken cancellationToken = default);

    /// <summary>Reconciles a bounded batch of due pending online payments using provider records.</summary>
    Task ReconcilePendingAsync(CancellationToken cancellationToken = default);
}
