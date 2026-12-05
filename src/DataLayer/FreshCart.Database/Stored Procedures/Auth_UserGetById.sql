CREATE PROCEDURE dbo.Auth_UserGetById
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        Email,
        DisplayName,
        CAST(CASE WHEN ProfilePicture IS NULL THEN 0 ELSE 1 END AS BIT) AS HasProfilePicture,
        PhoneNumber,
        CreatedOn,
        UpdatedOn
    FROM dbo.AspNetUsers
    WHERE Id = @UserId
      AND IsDeleted = 0;
END;
