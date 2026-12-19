namespace FreshCart.Common.Dto.Support;

/// <summary>Dedicated dto contract for SupportAttachmentFile.</summary>
public sealed class SupportAttachmentFile
{
    public Guid Id { get; set; }

    public Guid CaseId { get; set; }

    public Guid MessageId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public byte[] Bytes { get; set; } = Array.Empty<byte>();
}
