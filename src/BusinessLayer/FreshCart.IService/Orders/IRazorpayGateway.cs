using FreshCart.Common.Orders;

namespace FreshCart.IService.Orders;

public interface IRazorpayGateway
{
    /// <summary>Returns the public checkout key identifier without returning the signing secret.</summary>
    string GetPublicKeyId();

    /// <summary>Reads one provider order for authoritative receipt, amount and currency reconciliation.</summary>
    Task<GatewayOrderDetails> GetOrderAsync(string orderId, CancellationToken cancellationToken = default);

    /// <summary>Finds a previously created provider order by its stable unique receipt, without creating another order.</summary>
    Task<GatewayOrderDetails?> FindOrderAsync(string receipt, CancellationToken cancellationToken = default);

    /// <summary>Returns captured payments reported by the provider for one order.</summary>
    Task<IReadOnlyList<GatewayPayment>> GetCapturedPaymentsAsync(string orderId, CancellationToken cancellationToken = default);

    /// <summary>Validates the exact raw webhook bytes against the separately configured webhook signing secret.</summary>
    bool VerifyWebhookSignature(byte[] body, string signature);

    /// <summary>Reports whether online payment credentials and the gateway endpoint are configured without exposing credentials.</summary>
    PaymentAvailability GetAvailability();

    /// <summary>Creates a gateway order for the supplied total, currency, and receipt identifier.</summary>
    Task<RazorpayOrder> CreateOrderAsync(decimal amount, string currency, string receipt, CancellationToken cancellationToken = default);

    /// <summary>Checks a gateway payment signature against the configured signing secret.</summary>
    bool VerifyPaymentSignature(string orderId, string paymentId, string signature);
}
