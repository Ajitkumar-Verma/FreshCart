namespace FreshCart.Common.Responses.Get.Files;

/// <summary>A file returned inside the JSON envelope instead of as a raw download: the bytes are Base64 encoded.</summary>
public sealed class FileContentResponse
{
    /// <summary>File name with its extension, for example <c>invoice-FC123.pdf</c>.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Media type of the decoded bytes, for example <c>application/pdf</c>.</summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>Size of the decoded bytes in bytes.</summary>
    public long Size { get; set; }

    /// <summary>The file bytes, Base64 encoded (standard alphabet, with padding).</summary>
    public string ContentBase64 { get; set; } = string.Empty;
}
