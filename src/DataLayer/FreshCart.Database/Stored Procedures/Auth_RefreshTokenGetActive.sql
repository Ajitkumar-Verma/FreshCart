CREATE PROCEDURE dbo.Auth_RefreshTokenGetActive
    @TokenHash CHAR(64)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, UserId, TokenHash, TokenFamilyId, ExpiresAt, RevokedAt
    FROM dbo.RefreshTokens
    WHERE TokenHash = @TokenHash
      AND IsDeleted = 0
      AND RevokedAt IS NULL
      AND ExpiresAt > SYSUTCDATETIME();
END;
