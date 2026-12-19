namespace FreshCart.Common.Dto.Orders;
public sealed class GatewayOrderDetails
{
    public string Id { get; set; } = string.Empty;

    public string Receipt { get; set; } = string.Empty;

    public string Currency { get; set; } = string.Empty;

    public long Amount { get; set; }

    public string Status { get; set; } = string.Empty;
}
