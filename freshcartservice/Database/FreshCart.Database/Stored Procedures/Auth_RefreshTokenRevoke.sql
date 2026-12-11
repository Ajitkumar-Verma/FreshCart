CREATE PROCEDURE dbo.Auth_RefreshTokenRevoke
(
    @TokenId UNIQUEIDENTIFIER,
    @UpdatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.RefreshTokens
    SET    RevokedAt = SYSUTCDATETIME(),
           UpdatedBy = @UpdatedBy,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @TokenId
           AND IsDeleted = @IsDeleted
           AND RevokedAt IS NULL;
    SET @Succeeded = CAST (IIF (@@ROWCOUNT = 1, 1, 0) AS BIT);
END
