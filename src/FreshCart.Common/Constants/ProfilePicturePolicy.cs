namespace FreshCart.Common.Constants;

public static class ProfilePicturePolicy
{
    public const int MaximumBytes = 2 * 1024 * 1024;
    public const int MaximumRequestBytes = MaximumBytes + 64 * 1024;
    public const string Jpeg = "image/jpeg";
    public const string Png = "image/png";
}
