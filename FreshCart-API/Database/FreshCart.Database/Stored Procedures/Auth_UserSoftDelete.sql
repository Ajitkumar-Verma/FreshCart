CREATE PROCEDURE dbo.Auth_UserSoftDelete
(
    @UserId UNIQUEIDENTIFIER,
    @DeletedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Users
    SET    IsDeleted = 1,
           DeletedBy = @DeletedBy,
           DeletedAt = SYSUTCDATETIME(),
           UpdatedBy = @DeletedBy,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @UserId
           AND IsDeleted = @IsDeleted;
END
