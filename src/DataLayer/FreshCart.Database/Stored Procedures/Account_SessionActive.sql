CREATE PROCEDURE dbo.Account_SessionActive
    @UserId UNIQUEIDENTIFIER, @SessionId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CAST (CASE WHEN EXISTS (SELECT 1
                                   FROM   dbo.RefreshTokens
                                   WHERE  UserId = @UserId
                                          AND TokenFamilyId = @SessionId
                                          AND IsDeleted = 0
                                          AND RevokedAt IS NULL
                                          AND ExpiresAt > SYSUTCDATETIME()) THEN 1 ELSE 0 END AS BIT);
END;
