namespace FreshCart.Common.Support;
public sealed class SupportCaseDetail
{
    public SupportCase Case { get; set; } = new();

    public IReadOnlyList<SupportMessage> Messages { get; set; } = Array.Empty<SupportMessage>();

    public IReadOnlyList<SupportAttachment> Attachments { get; set; } = Array.Empty<SupportAttachment>();
}
