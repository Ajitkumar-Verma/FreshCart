using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Net.Http.Json;
using FreshCart.Common.Configuration;
using FreshCart.Common.Orders;
using FreshCart.IService.Orders;
using Microsoft.Extensions.Options;

namespace FreshCart.Service.Orders;

public sealed class RazorpayGateway(HttpClient httpClient, IOptions<RazorpayOptions> options) : IRazorpayGateway
{
    private readonly RazorpayOptions settings = options.Value;

    public async Task<RazorpayOrder> CreateOrderAsync(decimal amount, string currency, string receipt, CancellationToken cancellationToken = default)
    {
        EnsureConfigured();
        httpClient.BaseAddress = new Uri(settings.ApiBaseUrl, UriKind.Absolute);
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{settings.KeyId}:{settings.KeySecret}"));
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        var response = await httpClient.PostAsJsonAsync("orders", new
        {
            amount = decimal.ToInt64(decimal.Round(amount * 100m, 0, MidpointRounding.AwayFromZero)),
            currency = currency.ToUpperInvariant(),
            receipt
        }, cancellationToken);
        response.EnsureSuccessStatusCode();
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
        var id = payload.RootElement.GetProperty("id").GetString();
        if (string.IsNullOrWhiteSpace(id)) throw new InvalidOperationException("Razorpay returned an empty order id.");
        return new RazorpayOrder
        {
            Id = id,
            KeyId = settings.KeyId
        };
    }

    public bool VerifyPaymentSignature(string orderId, string paymentId, string signature)
    {
        if (string.IsNullOrWhiteSpace(settings.KeySecret) || string.IsNullOrWhiteSpace(orderId) ||
            string.IsNullOrWhiteSpace(paymentId) || string.IsNullOrWhiteSpace(signature)) return false;
        var expected = HMACSHA256.HashData(Encoding.UTF8.GetBytes(settings.KeySecret), Encoding.UTF8.GetBytes($"{orderId}|{paymentId}"));
        byte[] supplied;
        try { supplied = Convert.FromHexString(signature); }
        catch (FormatException) { return false; }
        return supplied.Length == expected.Length && CryptographicOperations.FixedTimeEquals(expected, supplied);
    }

    private void EnsureConfigured()
    {
        if (string.IsNullOrWhiteSpace(settings.KeyId) || string.IsNullOrWhiteSpace(settings.KeySecret))
            throw new InvalidOperationException("Razorpay credentials are not configured.");
    }
}
