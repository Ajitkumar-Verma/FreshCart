using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IService.Orders;
public interface IRazorpayGateway
{
    /// <summary>Returns the public checkout key identifier without returning the signing secret.</summary>
    /// <returns>The operation result.</returns>
    string GetPublicKeyId();

    /// <summary>Reads one provider order for authoritative receipt, amount and currency reconciliation.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.GatewayOrderDetails> GetOrderAsync(string orderId, CancellationToken cancellationToken = default);

    /// <summary>Finds a previously created provider order by its stable unique receipt, without creating another order.</summary>
    /// <param name="receipt">Receipt.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.GatewayOrderDetails?> FindOrderAsync(string receipt, CancellationToken cancellationToken = default);

    /// <summary>Returns captured payments reported by the provider for one order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Orders.GatewayPayment>> GetCapturedPaymentsAsync(string orderId, CancellationToken cancellationToken = default);

    /// <summary>Validates the exact raw webhook bytes against the separately configured webhook signing secret.</summary>
    /// <param name="body">Body.</param>
    /// <param name="signature">Signature.</param>
    /// <returns>The operation result.</returns>
    bool VerifyWebhookSignature(byte[] body, string signature);

    /// <summary>Reports whether online payment credentials and the gateway endpoint are configured without exposing credentials.</summary>
    /// <returns>The operation result.</returns>
    Entities.Orders.PaymentAvailability GetAvailability();

    /// <summary>Initializes the scoped service and returns checkout payment availability.</summary>
    /// <param name="cancellationToken">Cancels service initialization.</param>
    /// <returns>Payment availability without exposing gateway credentials.</returns>
    Task<Entities.Orders.PaymentAvailability> GetAvailabilityAsync(CancellationToken cancellationToken = default);

    /// <summary>Creates a gateway order for the supplied total, currency, and receipt identifier.</summary>
    /// <param name="amount">Amount.</param>
    /// <param name="currency">Currency.</param>
    /// <param name="receipt">Receipt.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.RazorpayOrder> CreateOrderAsync(decimal amount, string currency, string receipt, CancellationToken cancellationToken = default);

    /// <summary>Checks a gateway payment signature against the configured signing secret.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="paymentId">Payment Id.</param>
    /// <param name="signature">Signature.</param>
    /// <returns>The operation result.</returns>
    bool VerifyPaymentSignature(string orderId, string paymentId, string signature);
}
