using ResponseDTOs = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for CheckoutRequestStatus.</summary>
public sealed class CheckoutRequestStatusResponse
{
    public Guid RequestId { get; set; }

    public bool Completed { get; set; }

    public bool InProgress { get; set; }

    public bool NeedsReconciliation { get; set; }

    public ResponseDTOs.Get.Orders.OrderSummaryResponse? Order { get; set; }
}
