using DTOs = FreshCart.Common.Dto;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Net.Http.Json;
using FreshCart.Common.Configuration;
using FreshCart.IService.Orders;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Validation;
using System.Net;

namespace FreshCart.Service.Orders;
public sealed class RazorpayGateway(
    HttpClient httpClient,
    IOptions<RazorpayOptions> options,
    ILogger<RazorpayGateway> logger
)
    : IRazorpayGateway
{
    private readonly RazorpayOptions _settings = options.Value;

    public string GetPublicKeyId()
    {
        return _settings.KeyId;
    }

    public DTOs.Orders.PaymentAvailability GetAvailability()
    {
        return new()
        {
            RazorpayAvailable = !string.IsNullOrWhiteSpace(_settings.KeyId) && !string.IsNullOrWhiteSpace(_settings.KeySecret) && Uri.TryCreate(_settings.ApiBaseUrl, UriKind.Absolute, out var endpoint) && (endpoint.Scheme == Uri.UriSchemeHttps || endpoint.Scheme == Uri.UriSchemeHttp && endpoint.IsLoopback)
        };
    }

    public Task<DTOs.Orders.PaymentAvailability> GetAvailabilityAsync()
    {
        return Task.FromResult(GetAvailability());
    }

    public async Task<DTOs.Orders.RazorpayOrder> CreateOrderAsync(decimal amount, string currency, string receipt)
    {
        EnsureConfigured();
        Guard.ThrowIf<ValidationAppException>(amount < PaymentGatewayPolicy.MinimumAmount || amount > PaymentGatewayPolicy.MaximumAmount || !string.Equals(currency, PaymentGatewayPolicy.CurrencyCode, StringComparison.OrdinalIgnoreCase), AppErrorCodes.PaymentAmountInvalid);
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_settings.KeyId}:{_settings.KeySecret}"));
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(new Uri(_settings.ApiBaseUrl.TrimEnd('/') + "/"), "orders"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        request.Content = JsonContent.Create(new DTOs.Orders.RazorpayCreateOrderInput
        {
            Amount = decimal.ToInt64(decimal.Round(amount * 100m, 0, MidpointRounding.AwayFromZero)),
            Currency = currency.ToUpperInvariant(),
            Receipt = receipt
        });
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(PaymentGatewayPolicy.TimeoutSeconds));
        try
        {
            using var response = await httpClient.SendAsync(request, timeout.Token);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Razorpay order creation returned HTTP {StatusCode} for receipt {Receipt}.", (int)response.StatusCode, receipt);
                throw new PaymentUnavailableAppException(response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden ? AppErrorCodes.PaymentCredentialsInvalid : AppErrorCodes.PaymentUnavailable, (int)response.StatusCode >= 500);
            }

            using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync(timeout.Token));
            if (payload.RootElement.ValueKind != JsonValueKind.Object || !payload.RootElement.TryGetProperty("id", out var value) || value.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(value.GetString()))
                throw new PaymentUnavailableAppException(outcomeUncertain: true);

            return new DTOs.Orders.RazorpayOrder
            {
                Id = value.GetString()!,
                KeyId = _settings.KeyId
            };
        }
        catch (OperationCanceledException)
        {
            throw new PaymentUnavailableAppException(outcomeUncertain: true);
        }
        catch (HttpRequestException)
        {
            throw new PaymentUnavailableAppException(outcomeUncertain: true);
        }
        catch (JsonException)
        {
            throw new PaymentUnavailableAppException(outcomeUncertain: true);
        }
    }

    public bool VerifyPaymentSignature(string orderId, string paymentId, string signature)
    {
        if (string.IsNullOrWhiteSpace(_settings.KeySecret) || string.IsNullOrWhiteSpace(orderId) || string.IsNullOrWhiteSpace(paymentId) || string.IsNullOrWhiteSpace(signature))
            return false;
        var expected = HMACSHA256.HashData(Encoding.UTF8.GetBytes(_settings.KeySecret), Encoding.UTF8.GetBytes($"{orderId}|{paymentId}"));
        byte[] supplied;
        try
        {
            supplied = Convert.FromHexString(signature);
        }
        catch (FormatException)
        {
            return false;
        }

        return supplied.Length == expected.Length && CryptographicOperations.FixedTimeEquals(expected, supplied);
    }

    public async Task<DTOs.Orders.GatewayOrderDetails> GetOrderAsync(string orderId)
    {
        using var json = await ReadAsync("orders/" + Uri.EscapeDataString(orderId));

        return ReadOrderSafely(json.RootElement);
    }

    public async Task<DTOs.Orders.GatewayOrderDetails?> FindOrderAsync(string receipt)
    {
        using var json = await ReadAsync("orders?count=2&receipt=" + Uri.EscapeDataString(receipt));
        if (json.RootElement.ValueKind != JsonValueKind.Object || !json.RootElement.TryGetProperty("items", out var items) || items.ValueKind != JsonValueKind.Array)
            throw new PaymentUnavailableAppException();
        var matching = items.EnumerateArray().Select(ReadOrderSafely).Where(item => item.Receipt == receipt).ToArray();
        Guard.ThrowIf<ConflictAppException>(matching.Length > 1, AppErrorCodes.PaymentNotReady);

        return matching.SingleOrDefault();
    }

    public async Task<IReadOnlyList<DTOs.Orders.GatewayPayment>> GetCapturedPaymentsAsync(string orderId)
    {
        using var json = await ReadAsync("orders/" + Uri.EscapeDataString(orderId) + "/payments");
        try
        {
            if (json.RootElement.ValueKind != JsonValueKind.Object || !json.RootElement.TryGetProperty("items", out var items) || items.ValueKind != JsonValueKind.Array)
                throw new PaymentUnavailableAppException();

            return items.EnumerateArray().Where(item => item.GetProperty("status").GetString() == CheckoutReliability.Captured).Select(item => new DTOs.Orders.GatewayPayment
            {
                Id = item.GetProperty("id").GetString()!,
                OrderId = item.GetProperty("order_id").GetString()!,
                Amount = item.GetProperty("amount").GetInt64(),
                Currency = item.GetProperty("currency").GetString()!,
                Status = CheckoutReliability.Captured
            }).ToArray();
        }
        catch (Exception exception)when (exception is KeyNotFoundException or InvalidOperationException or FormatException)
        {
            throw new PaymentUnavailableAppException();
        }
    }

    public bool VerifyWebhookSignature(byte[] body, string signature)
    {
        if (string.IsNullOrWhiteSpace(_settings.WebhookSecret))
            return false;
        byte[] supplied;
        try
        {
            supplied = Convert.FromHexString(signature);
        }
        catch (FormatException)
        {
            return false;
        }

        var expected = HMACSHA256.HashData(Encoding.UTF8.GetBytes(_settings.WebhookSecret), body);

        return supplied.Length == expected.Length && CryptographicOperations.FixedTimeEquals(supplied, expected);
    }

    /// <summary>Sends an authenticated GET to the gateway and parses the JSON answer.</summary>
    /// <param name="endpoint">The endpoint relative to the gateway base address.</param>
    /// <returns>The parsed document.</returns>
    private async Task<JsonDocument> ReadAsync(string endpoint)
    {
        EnsureConfigured();
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(new Uri(_settings.ApiBaseUrl.TrimEnd('/') + "/"), endpoint));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_settings.KeyId}:{_settings.KeySecret}")));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(PaymentGatewayPolicy.TimeoutSeconds));
        try
        {
            using var response = await httpClient.SendAsync(request, timeout.Token);
            if (!response.IsSuccessStatusCode)
                throw new PaymentUnavailableAppException();

            return JsonDocument.Parse(await response.Content.ReadAsStringAsync(timeout.Token));
        }
        catch (OperationCanceledException)
        {
            throw new PaymentUnavailableAppException();
        }
        catch (HttpRequestException)
        {
            throw new PaymentUnavailableAppException();
        }
        catch (JsonException)
        {
            throw new PaymentUnavailableAppException();
        }
        catch (InvalidOperationException)
        {
            throw new PaymentUnavailableAppException();
        }
    }

    /// <summary>Reads a gateway order and turns malformed provider data into a payment-unavailable error.</summary>
    /// <param name="value">The JSON element of the order.</param>
    /// <returns>The gateway order.</returns>
    private static DTOs.Orders.GatewayOrderDetails ReadOrderSafely(JsonElement value)
    {
        try
        {
            return ReadOrder(value);
        }
        catch (Exception exception)when (exception is KeyNotFoundException or InvalidOperationException or FormatException)
        {
            throw new PaymentUnavailableAppException();
        }
    }

    /// <summary>Reads a gateway order from its JSON element.</summary>
    /// <param name="value">The JSON element of the order.</param>
    /// <returns>The gateway order.</returns>
    private static DTOs.Orders.GatewayOrderDetails ReadOrder(JsonElement value)
    {
        return new()
        {
            Id = value.GetProperty("id").GetString()!,
            Receipt = value.GetProperty("receipt").GetString()!,
            Amount = value.GetProperty("amount").GetInt64(),
            Currency = value.GetProperty("currency").GetString()!,
            Status = value.GetProperty("status").GetString()!
        };
    }

    /// <summary>Requires that the gateway credentials and endpoint are configured.</summary>
    /// <returns>Nothing; throws a payment-unavailable error when they are not.</returns>
    private void EnsureConfigured()
    {
        if (!GetAvailability().RazorpayAvailable)
            throw new PaymentUnavailableAppException(AppErrorCodes.PaymentNotConfigured);
    }
}
