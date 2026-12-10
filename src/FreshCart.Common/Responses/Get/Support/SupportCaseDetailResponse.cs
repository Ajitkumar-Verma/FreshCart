using Responses = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Support;

/// <summary>Dedicated response contract for SupportCaseDetail.</summary>
public sealed class SupportCaseDetailResponse
{
    public Responses.Get.Support.SupportCaseResponse Case { get; set; } = new();

    public IReadOnlyList<Responses.Get.Support.SupportMessageResponse> Messages { get; set; } = Array.Empty<Responses.Get.Support.SupportMessageResponse>();

    public IReadOnlyList<Responses.Get.Support.SupportAttachmentResponse> Attachments { get; set; } = Array.Empty<Responses.Get.Support.SupportAttachmentResponse>();
}
