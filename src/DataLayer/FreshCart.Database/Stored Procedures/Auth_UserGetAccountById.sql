CREATE PROCEDURE dbo.Auth_UserGetAccountById
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Email, NormalizedEmail, UserName, NormalizedUserName, DisplayName, PhoneNumber, PasswordHash, SecurityStamp
    FROM dbo.AspNetUsers
    WHERE Id = @UserId
      AND IsDeleted = 0;
END;
