namespace FreshCart.Common.Dto.Auth;

/// <summary>Dedicated dto contract for ProfilePicture.</summary>
public sealed class ProfilePicture
{
    public byte[] Content { get; set; } = Array.Empty<byte>();

    public string ContentType { get; set; } = string.Empty;
}
