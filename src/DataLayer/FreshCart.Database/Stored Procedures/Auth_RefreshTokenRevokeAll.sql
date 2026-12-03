CREATE PROCEDURE dbo.Auth_RefreshTokenRevokeAll
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.RefreshTokens
    SET RevokedAt = SYSUTCDATETIME(), UpdatedBy = @UserId, UpdatedOn = SYSUTCDATETIME()
    WHERE UserId = @UserId AND IsDeleted = 0 AND RevokedAt IS NULL;
END;
