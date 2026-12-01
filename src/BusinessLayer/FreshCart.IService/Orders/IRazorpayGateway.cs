namespace FreshCart.IService.Orders;

public sealed record RazorpayOrder(string Id, string KeyId);

public interface IRazorpayGateway
{
    Task<RazorpayOrder> CreateOrderAsync(decimal amount, string currency, string receipt, CancellationToken cancellationToken = default);
    bool VerifyPaymentSignature(string orderId, string paymentId, string signature);
}
