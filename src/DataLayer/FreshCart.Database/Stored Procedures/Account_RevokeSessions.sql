CREATE PROCEDURE dbo.Account_RevokeSessions
    @UserId UNIQUEIDENTIFIER, @CurrentSessionId UNIQUEIDENTIFIER, @SessionId UNIQUEIDENTIFIER=NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.RefreshTokens
    SET    RevokedAt = SYSUTCDATETIME(),
           UpdatedBy = @UserId,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  UserId = @UserId
           AND TokenFamilyId <> @CurrentSessionId
           AND (@SessionId IS NULL
                OR TokenFamilyId = @SessionId)
           AND IsDeleted = 0
           AND RevokedAt IS NULL;
END;
