CREATE PROCEDURE dbo.Auth_UserPasswordUpdate
    @UserId UNIQUEIDENTIFIER,
    @PasswordHash NVARCHAR(MAX),
    @SecurityStamp NVARCHAR(64)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.AspNetUsers
    SET PasswordHash = @PasswordHash, SecurityStamp = @SecurityStamp,
        UpdatedBy = @UserId, UpdatedOn = SYSUTCDATETIME()
    WHERE Id = @UserId AND IsDeleted = 0;
END;
