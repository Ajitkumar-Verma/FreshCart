CREATE PROCEDURE dbo.Account_Sessions
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   TokenFamilyId AS Id,
             MIN(CreatedOn) AS CreatedOn,
             MAX(CreatedOn) AS LastRenewedOn,
             MAX(ExpiresAt) AS ExpiresAt
    FROM     dbo.RefreshTokens
    WHERE    UserId = @UserId
             AND IsDeleted = @IsDeleted
    GROUP BY TokenFamilyId
    HAVING   MAX(CASE WHEN RevokedAt IS NULL
                           AND ExpiresAt > SYSUTCDATETIME() THEN 1 ELSE 0 END) = 1
    ORDER BY MAX(CreatedOn) DESC, TokenFamilyId;
END
