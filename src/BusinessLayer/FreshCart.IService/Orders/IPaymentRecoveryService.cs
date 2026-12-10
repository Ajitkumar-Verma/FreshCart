using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IService.Orders;
public interface IPaymentRecoveryService
{
    /// <summary>Reconciles and returns an owned active pending order for continuing its existing gateway payment without creating another order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.OrderSummary> ResumeAsync(Guid orderId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Verifies the signed checkout callback and authoritative captured payment before applying one financial transition.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.PaymentRecord> VerifyAsync(Guid orderId, DTOs.Orders.RazorpayVerificationInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Validates raw provider events and records each supported signed event transactionally without regressing completed financial states.</summary>
    /// <param name="body">Body.</param>
    /// <param name="signature">Signature.</param>
    /// <param name="eventId">Event Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task ProcessWebhookAsync(byte[] body, string signature, string eventId, CancellationToken cancellationToken = default);

    /// <summary>Reconciles a bounded batch of due pending online payments using provider records.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task ReconcilePendingAsync(CancellationToken cancellationToken = default);
}
