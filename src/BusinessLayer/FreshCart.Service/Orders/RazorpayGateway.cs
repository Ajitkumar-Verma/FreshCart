using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Net.Http.Json;
using FreshCart.Common.Configuration;
using FreshCart.Common.Orders;
using FreshCart.IService.Orders;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using System.Net;

namespace FreshCart.Service.Orders;

public sealed class RazorpayGateway(HttpClient httpClient, IOptions<RazorpayOptions> options, ILogger<RazorpayGateway> logger) : IRazorpayGateway
{
    private readonly RazorpayOptions settings = options.Value;

    public PaymentAvailability GetAvailability() => new()
    {
        RazorpayAvailable = !string.IsNullOrWhiteSpace(settings.KeyId) && !string.IsNullOrWhiteSpace(settings.KeySecret)
            && Uri.TryCreate(settings.ApiBaseUrl, UriKind.Absolute, out var endpoint)
            && (endpoint.Scheme == Uri.UriSchemeHttps || endpoint.Scheme == Uri.UriSchemeHttp && endpoint.IsLoopback)
    };

    public async Task<RazorpayOrder> CreateOrderAsync(decimal amount, string currency, string receipt, CancellationToken cancellationToken = default)
    {
        EnsureConfigured();
        if (amount < PaymentGatewayPolicy.MinimumAmount || amount > PaymentGatewayPolicy.MaximumAmount ||
            !string.Equals(currency, PaymentGatewayPolicy.CurrencyCode, StringComparison.OrdinalIgnoreCase))
            throw new ValidationAppException(AppErrorCodes.PaymentAmountInvalid);
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{settings.KeyId}:{settings.KeySecret}"));
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(new Uri(settings.ApiBaseUrl.TrimEnd('/') + "/"), "orders"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        request.Content = JsonContent.Create(new RazorpayCreateOrderRequest
        {
            Amount = decimal.ToInt64(decimal.Round(amount * 100m, 0, MidpointRounding.AwayFromZero)),
            Currency = currency.ToUpperInvariant(),
            Receipt = receipt
        });
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(PaymentGatewayPolicy.TimeoutSeconds));
        try
        {
            using var response = await httpClient.SendAsync(request, timeout.Token);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Razorpay order creation returned HTTP {StatusCode} for receipt {Receipt}.", (int)response.StatusCode, receipt);
                throw new PaymentUnavailableAppException(response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden
                    ? AppErrorCodes.PaymentCredentialsInvalid : AppErrorCodes.PaymentUnavailable);
            }
            using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync(timeout.Token));
            if (payload.RootElement.ValueKind != JsonValueKind.Object || !payload.RootElement.TryGetProperty("id", out var value)
                || value.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(value.GetString()))
                throw new PaymentUnavailableAppException();
            return new RazorpayOrder { Id = value.GetString()!, KeyId = settings.KeyId };
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { throw new PaymentUnavailableAppException(); }
        catch (HttpRequestException) { throw new PaymentUnavailableAppException(); }
        catch (JsonException) { throw new PaymentUnavailableAppException(); }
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
        if (!GetAvailability().RazorpayAvailable)
            throw new PaymentUnavailableAppException(AppErrorCodes.PaymentNotConfigured);
    }
}
