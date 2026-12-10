using Responses = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for ReturnOverview.</summary>
public sealed class ReturnOverviewResponse
{
    public IReadOnlyList<Responses.Get.Orders.ReturnRecordResponse> Requests { get; set; } = Array.Empty<Responses.Get.Orders.ReturnRecordResponse>();

    public IReadOnlyList<Responses.Get.Orders.ReturnOptionResponse> EligibleItems { get; set; } = Array.Empty<Responses.Get.Orders.ReturnOptionResponse>();
}
