namespace FreshCart.Common.Constants;

public static class PasswordPolicy
{
    public const string TokenPurpose = "FreshCart.PasswordReset.v1";
    public const string ProtectionApplicationName = "FreshCart";
    public const int TokenLifetimeMinutes = 30;
    public const int EmailTimeoutSeconds = 30;
    public const string RateLimitPolicy = "password-operations";
    public const int RequestsPerWindow = 5;
    public const int WindowMinutes = 15;
    public const string InvalidResetToken = "password_reset_invalid";
    public const string CurrentPasswordInvalid = "current_password_invalid";
    public const string PasswordUnchanged = "password_unchanged";
    public const string RecoveryNotConfigured = "password_recovery_not_configured";
    public const string ResetEmailTitle = "password_reset_email_title";
    public const string ResetEmailBody = "password_reset_email_body";
    public const string ForgotAccepted = "password_forgot_accepted";
    public const string PasswordUpdated = "password_updated";
    public const string TooManyRequests = "too_many_requests";
}
