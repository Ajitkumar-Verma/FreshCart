namespace FreshCart.Repository;
public static class AccountSecurityProcedures
{
    public const string ConfirmEmail = "dbo.Account_ConfirmEmail";
    public const string Sessions = "dbo.Account_Sessions";
    public const string SessionActive = "dbo.Account_SessionActive";
    public const string RevokeSessions = "dbo.Account_RevokeSessions";
}
