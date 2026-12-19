namespace FreshCart.Common.Dto.Files;

/// <summary>A generated or stored file carried between layers: the bytes with the name and media type the client needs.</summary>
public sealed class FileContent
{
    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public byte[] Content { get; set; } = Array.Empty<byte>();
}
