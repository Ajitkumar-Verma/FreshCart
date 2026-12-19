namespace FreshCart.Common.Dto.Orders;
public sealed class RazorpayCreateOrderInput
{
    public long Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public string Receipt { get; set; } = string.Empty;
}
