CREATE PROCEDURE dbo.Account_SessionActive
(
    @UserId UNIQUEIDENTIFIER,
    @SessionId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT CAST (CASE WHEN EXISTS (SELECT 1
                                   FROM   dbo.RefreshTokens
                                   WHERE  UserId = @UserId
                                          AND TokenFamilyId = @SessionId
                                          AND IsDeleted = @IsDeleted
                                          AND RevokedAt IS NULL
                                          AND ExpiresAt > SYSUTCDATETIME()) THEN 1 ELSE 0 END AS BIT);
END
