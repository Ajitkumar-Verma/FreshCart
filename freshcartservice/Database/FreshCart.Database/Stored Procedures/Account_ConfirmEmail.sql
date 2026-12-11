CREATE PROCEDURE dbo.Account_ConfirmEmail
(
    @UserId UNIQUEIDENTIFIER,
    @NormalizedEmail NVARCHAR (256),
    @SecurityStamp NVARCHAR (MAX),
    @EmailVersion UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.Users
    SET    EmailConfirmed = 1,
           UpdatedBy      = @UserId,
           UpdatedOn      = SYSUTCDATETIME()
    WHERE  Id = @UserId
           AND IsDeleted = @IsDeleted
           AND EmailConfirmed = 0
           AND EmailVerificationVersion = @EmailVersion
           AND NormalizedEmail = @NormalizedEmail
           AND ISNULL(SecurityStamp, '') = ISNULL(@SecurityStamp, '');
    SET @Succeeded = CAST (CASE WHEN @@ROWCOUNT = 1 THEN 1 ELSE 0 END AS BIT);
END
