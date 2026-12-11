using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Support;
public sealed class SupportCaseDetail
{
    public Entities.Support.SupportCase Case { get; set; } = new();

    public IReadOnlyList<Entities.Support.SupportMessage> Messages { get; set; } = Array.Empty<Entities.Support.SupportMessage>();

    public IReadOnlyList<Entities.Support.SupportAttachment> Attachments { get; set; } = Array.Empty<Entities.Support.SupportAttachment>();
}
