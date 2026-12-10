CREATE PROCEDURE dbo.Auth_RefreshTokenRevoke
(
    @TokenId UNIQUEIDENTIFIER,
    @UpdatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.RefreshTokens
    SET    RevokedAt = SYSUTCDATETIME(),
           UpdatedBy = @UpdatedBy,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @TokenId
           AND IsDeleted = @IsDeleted
           AND RevokedAt IS NULL;
    SELECT CAST (IIF (@@ROWCOUNT = 1, 1, 0) AS BIT);
END
