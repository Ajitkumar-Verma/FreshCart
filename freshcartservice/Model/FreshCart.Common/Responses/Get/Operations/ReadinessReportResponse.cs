using ResponseDTOs = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Operations;

/// <summary>Dedicated response contract for ReadinessReport.</summary>
public sealed class ReadinessReportResponse
{
    public bool Ready { get; set; }

    public string RuntimeVersion { get; set; } = string.Empty;

    public IReadOnlyList<ResponseDTOs.Get.Operations.ReadinessCheckResponse> Checks { get; set; } = Array.Empty<ResponseDTOs.Get.Operations.ReadinessCheckResponse>();
}
