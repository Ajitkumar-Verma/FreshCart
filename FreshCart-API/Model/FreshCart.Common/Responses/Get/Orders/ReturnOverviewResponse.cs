using ResponseDTOs = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for ReturnOverview.</summary>
public sealed class ReturnOverviewResponse
{
    public IReadOnlyList<ResponseDTOs.Get.Orders.ReturnRecordResponse> Requests { get; set; } = Array.Empty<ResponseDTOs.Get.Orders.ReturnRecordResponse>();

    public IReadOnlyList<ResponseDTOs.Get.Orders.ReturnOptionResponse> EligibleItems { get; set; } = Array.Empty<ResponseDTOs.Get.Orders.ReturnOptionResponse>();
}
