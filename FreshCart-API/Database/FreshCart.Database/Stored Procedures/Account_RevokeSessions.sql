CREATE PROCEDURE dbo.Account_RevokeSessions
(
    @UserId UNIQUEIDENTIFIER,
    @CurrentSessionId UNIQUEIDENTIFIER,
    @SessionId UNIQUEIDENTIFIER=NULL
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
           AND TokenFamilyId <> @CurrentSessionId
           AND (@SessionId IS NULL
                OR TokenFamilyId = @SessionId)
           AND IsDeleted = @IsDeleted
           AND RevokedAt IS NULL;
END
