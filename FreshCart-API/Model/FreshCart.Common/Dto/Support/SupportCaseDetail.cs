using DTOs = FreshCart.Common.Dto;
namespace FreshCart.Common.Dto.Support;

/// <summary>Dedicated dto contract for SupportCaseDetail.</summary>
public sealed class SupportCaseDetail
{
    public DTOs.Support.SupportCase Case { get; set; } = new();

    public IReadOnlyList<DTOs.Support.SupportMessage> Messages { get; set; } = Array.Empty<DTOs.Support.SupportMessage>();

    public IReadOnlyList<DTOs.Support.SupportAttachment> Attachments { get; set; } = Array.Empty<DTOs.Support.SupportAttachment>();
}
