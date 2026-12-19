CREATE PROCEDURE dbo.System_IndexReadiness
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST (CASE WHEN COL_LENGTH(N'dbo.UserLogins', N'LoginProvider') + COL_LENGTH(N'dbo.UserLogins', N'ProviderKey') <= 1700
                           AND 16 + COL_LENGTH(N'dbo.UserTokens', N'LoginProvider') + COL_LENGTH(N'dbo.UserTokens', N'Name') <= 1700 THEN 1 ELSE 0 END AS BIT);
END
