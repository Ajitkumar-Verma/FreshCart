namespace FreshCart.Common.Entities.Orders;
public sealed class OrderCreateCommand
{
    public int RewardsRedeemed { get; set; }

    public bool RewardsEligible { get; set; }

    public Guid Id { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public Guid UserId { get; set; }

    public Guid AddressId { get; set; }

    public byte OrderStatus { get; set; }

    public byte PaymentStatus { get; set; }

    public decimal Subtotal { get; set; }

    public decimal DeliveryFee { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal GrandTotal { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;
}
