namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for PaymentAvailability.</summary>
public sealed class PaymentAvailabilityResponse
{
    public bool CashOnDeliveryAvailable { get; set; } = true;

    public bool RazorpayAvailable { get; set; }
}
