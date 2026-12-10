namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for PaymentRecord.</summary>
public sealed class PaymentRecordResponse
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public byte Method { get; set; }

    public byte Status { get; set; }

    public decimal Amount { get; set; }

    public string? GatewayReference { get; set; }

    public string? GatewayOrderId { get; set; }

    public DateTime? PaidAt { get; set; }
}
