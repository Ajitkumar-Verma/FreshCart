namespace FreshCart.Common.Orders;

public sealed class RazorpayCreateOrderRequest
{
    public long Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public string Receipt { get; set; } = string.Empty;
}
