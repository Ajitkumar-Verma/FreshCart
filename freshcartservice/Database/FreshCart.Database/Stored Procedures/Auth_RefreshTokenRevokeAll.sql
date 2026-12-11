CREATE PROCEDURE dbo.Auth_RefreshTokenRevokeAll
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.RefreshTokens
    SET    RevokedAt = SYSUTCDATETIME(),
           UpdatedBy = @UserId,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  UserId = @UserId
           AND IsDeleted = @IsDeleted
           AND RevokedAt IS NULL;
END
