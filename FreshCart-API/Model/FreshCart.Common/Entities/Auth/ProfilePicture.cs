namespace FreshCart.Common.Entities.Auth;
public sealed class ProfilePicture
{
    public byte[] Content { get; set; } = Array.Empty<byte>();

    public string ContentType { get; set; } = string.Empty;
}
