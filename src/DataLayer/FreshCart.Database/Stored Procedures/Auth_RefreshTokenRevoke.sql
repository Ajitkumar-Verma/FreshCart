CREATE PROCEDURE dbo.Auth_RefreshTokenRevoke
    @TokenId UNIQUEIDENTIFIER,
    @UpdatedBy UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.RefreshTokens
    SET RevokedAt = SYSUTCDATETIME(), UpdatedBy = @UpdatedBy, UpdatedOn = SYSUTCDATETIME()
    WHERE Id = @TokenId AND IsDeleted = 0 AND RevokedAt IS NULL;

    SELECT CAST(IIF(@@ROWCOUNT = 1, 1, 0) AS BIT);
END;
