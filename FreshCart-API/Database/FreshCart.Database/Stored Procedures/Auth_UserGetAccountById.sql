CREATE PROCEDURE dbo.Auth_UserGetAccountById
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT Id,
           Email,
           NormalizedEmail,
           UserName,
           NormalizedUserName,
           DisplayName,
           PhoneNumber,
           PasswordHash,
           SecurityStamp,
           EmailConfirmed,
           EmailVerificationVersion
    FROM   dbo.Users
    WHERE  Id = @UserId
           AND IsDeleted = @IsDeleted;
END
