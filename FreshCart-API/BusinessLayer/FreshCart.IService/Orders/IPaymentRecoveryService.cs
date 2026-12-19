using DTOs = FreshCart.Common.Dto;

namespace FreshCart.IService.Orders;
/// <summary>Confirms and recovers online payments from gateway callbacks, webhooks and reconciliation.</summary>
public interface IPaymentRecoveryService
{
    /// <summary>Reconciles and returns an owned active pending order for continuing its existing gateway payment without creating another order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.OrderSummary> ResumeAsync(Guid orderId, Guid actorUserId);

    /// <summary>Verifies the signed checkout callback and authoritative captured payment before applying one financial transition.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.PaymentRecord> VerifyAsync(Guid orderId, DTOs.Orders.RazorpayVerificationInput request, Guid actorUserId);

    /// <summary>Validates raw provider events and records each supported signed event transactionally without regressing completed financial states.</summary>
    /// <param name="body">Body.</param>
    /// <param name="signature">Signature.</param>
    /// <param name="eventId">Event Id.</param>
    /// <returns>The operation result.</returns>
    Task ProcessWebhookAsync(byte[] body, string signature, string eventId);

    /// <summary>Reconciles a bounded batch of due pending online payments using provider records.</summary>
    /// <returns>The operation result.</returns>
    Task ReconcilePendingAsync();
}
