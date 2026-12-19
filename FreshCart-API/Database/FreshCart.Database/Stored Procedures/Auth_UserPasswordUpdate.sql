CREATE PROCEDURE dbo.Auth_UserPasswordUpdate
(
    @UserId UNIQUEIDENTIFIER,
    @PasswordHash NVARCHAR (MAX),
    @SecurityStamp NVARCHAR (64)
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Users
    SET    PasswordHash  = @PasswordHash,
           SecurityStamp = @SecurityStamp,
           UpdatedBy     = @UserId,
           UpdatedOn     = SYSUTCDATETIME()
    WHERE  Id = @UserId
           AND IsDeleted = @IsDeleted;
END
