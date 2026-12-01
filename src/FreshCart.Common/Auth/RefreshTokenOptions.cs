namespace FreshCart.Common.Auth;

public static class RefreshTokenOptions
{
    public const int Bytes = 64;

    public const int MinimumLifetimeDays = 1;

    public const int MaximumLifetimeDays = 90;
}
