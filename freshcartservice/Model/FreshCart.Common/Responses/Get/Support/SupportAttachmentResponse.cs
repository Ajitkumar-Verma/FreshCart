namespace FreshCart.Common.Responses.Get.Support;

/// <summary>Dedicated response contract for SupportAttachment.</summary>
public sealed class SupportAttachmentResponse
{
    public Guid Id { get; set; }

    public Guid CaseId { get; set; }

    public Guid MessageId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public int Size { get; set; }

    public DateTime CreatedOn { get; set; }
}
