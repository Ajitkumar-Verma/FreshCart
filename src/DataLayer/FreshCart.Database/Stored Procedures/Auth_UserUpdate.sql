CREATE PROCEDURE dbo.Auth_UserUpdate
    @UserId UNIQUEIDENTIFIER,
    @Email NVARCHAR(256),
    @NormalizedEmail NVARCHAR(256),
    @UserName NVARCHAR(256),
    @NormalizedUserName NVARCHAR(256),
    @DisplayName NVARCHAR(160),
    @PhoneNumber NVARCHAR(30) = NULL,
    @UpdatedBy UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.AspNetUsers
    SET EmailVerificationVersion = CASE WHEN NormalizedEmail = @NormalizedEmail THEN EmailVerificationVersion ELSE NEWID() END,
        EmailConfirmed = CASE WHEN NormalizedEmail = @NormalizedEmail THEN EmailConfirmed ELSE 0 END,
        Email = @Email,
        NormalizedEmail = @NormalizedEmail,
        UserName = @UserName,
        NormalizedUserName = @NormalizedUserName,
        DisplayName = @DisplayName,
        PhoneNumber = @PhoneNumber,
        UpdatedBy = @UpdatedBy,
        UpdatedOn = SYSUTCDATETIME()
    WHERE Id = @UserId
      AND IsDeleted = 0;
END;
