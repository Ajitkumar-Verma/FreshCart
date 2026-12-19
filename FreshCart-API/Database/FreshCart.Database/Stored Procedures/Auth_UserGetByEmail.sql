CREATE PROCEDURE dbo.Auth_UserGetByEmail
(
    @NormalizedEmail NVARCHAR (256)
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT TOP (1) Id,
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
    WHERE  NormalizedEmail = @NormalizedEmail
           AND IsDeleted = @IsDeleted;
END
