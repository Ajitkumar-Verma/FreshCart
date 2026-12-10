namespace FreshCart.Repository;
public static class OrderEmailsProcedures
{
    public const string Create = "dbo.OrderEmail_Create";
    public const string CreateInbox = "dbo.Notification_Create";
    public const string Claim = "dbo.OrderEmail_Claim";
    public const string Complete = "dbo.OrderEmail_Complete";
    public const string GetRecent = "dbo.OrderEmail_GetRecent";
    public const string RetryFailed = "dbo.OrderEmail_RetryFailed";
}
