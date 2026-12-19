namespace FreshCart.Common.Constants;
public static class ProfilePicturePolicy
{
    public const int MaximumBytes = 2 * 1024 * 1024;
    public const int MaximumRequestBytes = (MaximumBytes + 2) / 3 * 4 + FileTransferPolicy.EnvelopeBytes;
    public const string Jpeg = "image/jpeg";
    public const string Png = "image/png";
    public const string JpegFileName = "profile-picture.jpg";
    public const string PngFileName = "profile-picture.png";
}
