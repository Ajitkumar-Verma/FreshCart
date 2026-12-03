using FreshCart.Common.Orders;

namespace FreshCart.IService.Orders;

public interface IRazorpayGateway
{
    /// <summary>Reports whether online payment credentials and the gateway endpoint are configured without exposing credentials.</summary>
    PaymentAvailability GetAvailability();

    /// <summary>Creates a gateway order for the supplied total, currency, and receipt identifier.</summary>
    Task<RazorpayOrder> CreateOrderAsync(decimal amount, string currency, string receipt, CancellationToken cancellationToken = default);

    /// <summary>Checks a gateway payment signature against the configured signing secret.</summary>
    bool VerifyPaymentSignature(string orderId, string paymentId, string signature);
}
