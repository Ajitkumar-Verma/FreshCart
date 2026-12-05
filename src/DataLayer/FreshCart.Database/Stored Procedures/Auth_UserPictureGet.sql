CREATE PROCEDURE dbo.Auth_UserPictureGet
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ProfilePicture AS Content, ProfilePictureContentType AS ContentType
    FROM dbo.AspNetUsers
    WHERE Id = @UserId AND IsDeleted = 0 AND ProfilePicture IS NOT NULL;
END;
