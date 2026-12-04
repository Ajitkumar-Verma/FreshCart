CREATE PROCEDURE dbo.System_IndexReadiness
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CAST (CASE WHEN COL_LENGTH(N'dbo.AspNetUserLogins', N'LoginProvider') + COL_LENGTH(N'dbo.AspNetUserLogins', N'ProviderKey') <= 1700
                           AND 16 + COL_LENGTH(N'dbo.AspNetUserTokens', N'LoginProvider') + COL_LENGTH(N'dbo.AspNetUserTokens', N'Name') <= 1700 THEN 1 ELSE 0 END AS BIT);
END;
