using ResponseDTOs = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Support;

/// <summary>Dedicated response contract for SupportCaseDetail.</summary>
public sealed class SupportCaseDetailResponse
{
    public ResponseDTOs.Get.Support.SupportCaseResponse Case { get; set; } = new();

    public IReadOnlyList<ResponseDTOs.Get.Support.SupportMessageResponse> Messages { get; set; } = Array.Empty<ResponseDTOs.Get.Support.SupportMessageResponse>();

    public IReadOnlyList<ResponseDTOs.Get.Support.SupportAttachmentResponse> Attachments { get; set; } = Array.Empty<ResponseDTOs.Get.Support.SupportAttachmentResponse>();
}
