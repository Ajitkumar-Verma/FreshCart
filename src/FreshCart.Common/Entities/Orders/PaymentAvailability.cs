namespace FreshCart.Common.Entities.Orders;
public sealed class PaymentAvailability
{
    public bool CashOnDeliveryAvailable { get; set; } = true;

    public bool RazorpayAvailable { get; set; }
}
