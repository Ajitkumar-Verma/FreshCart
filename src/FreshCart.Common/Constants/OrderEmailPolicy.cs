namespace FreshCart.Common.Constants;

public static class OrderEmailPolicy
{
    public const byte Pending = 0;
    public const byte Processing = 1;
    public const byte Sent = 2;
    public const byte Failed = 3;
    public const int MaximumAttempts = 5;
    public const int LeaseSeconds = 300;
    public const int SendTimeoutSeconds = 30;
    public const int PollSeconds = 10;
    public const int MaximumListSize = 200;
    public const int InitialRetryDelaySeconds = 30;
    public const int MaximumRetryDelaySeconds = 3600;
    public const int MaximumRetryExponent = 7;
    public const string OrdersPageFragment = "#orders";
}

