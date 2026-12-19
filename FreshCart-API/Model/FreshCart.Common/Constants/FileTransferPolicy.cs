namespace FreshCart.Common.Constants;

/// <summary>Size rules for files that travel inside JSON as Base64 text.</summary>
public static class FileTransferPolicy
{
    /// <summary>Largest decoded file any upload endpoint accepts, in bytes (the support and product image limit).</summary>
    public const int MaximumBytes = 5 * 1024 * 1024;

    /// <summary>Room for the JSON property names, file name, content type and other fields around the Base64 text.</summary>
    public const int EnvelopeBytes = 64 * 1024;

    /// <summary>Longest Base64 text, with padding, that encodes <see cref="MaximumBytes" />.</summary>
    public const int MaximumBase64Length = (MaximumBytes + 2) / 3 * 4;

    /// <summary>Largest JSON request body of an upload endpoint (Base64 adds about one third to the file size).</summary>
    public const int MaximumRequestBytes = MaximumBase64Length + EnvelopeBytes;
}
