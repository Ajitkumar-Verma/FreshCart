namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for PaymentAvailability.</summary>
public sealed class PaymentAvailability
{
    public bool CashOnDeliveryAvailable { get; set; } = true;

    public bool RazorpayAvailable { get; set; }
}
