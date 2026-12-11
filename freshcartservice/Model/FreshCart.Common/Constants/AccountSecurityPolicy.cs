namespace FreshCart.Common.Constants;
public static class AccountSecurityPolicy
{
    public const string TokenPurpose = "FreshCart.EmailVerification.v1";
    public const int TokenLifetimeMinutes = 60;
    public const string InvalidToken = "email_verification_invalid";
    public const string NotConfigured = "email_verification_not_configured";
    public const string EmailTitle = "email_verification_title";
    public const string EmailBody = "email_verification_body";
}
