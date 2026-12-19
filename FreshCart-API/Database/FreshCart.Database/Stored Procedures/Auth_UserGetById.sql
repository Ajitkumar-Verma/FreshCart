CREATE PROCEDURE dbo.Auth_UserGetById
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT Id,
           Email,
           DisplayName,
           CAST (CASE WHEN ProfilePicture IS NULL THEN 0 ELSE 1 END AS BIT) AS HasProfilePicture,
           PhoneNumber,
           CreatedOn,
           UpdatedOn
    FROM   dbo.Users
    WHERE  Id = @UserId
           AND IsDeleted = @IsDeleted;
END
