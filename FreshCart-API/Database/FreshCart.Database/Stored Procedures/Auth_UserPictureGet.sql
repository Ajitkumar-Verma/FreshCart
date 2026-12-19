CREATE PROCEDURE dbo.Auth_UserPictureGet
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT ProfilePicture AS Content,
           ProfilePictureContentType AS ContentType
    FROM   dbo.Users
    WHERE  Id = @UserId
           AND IsDeleted = @IsDeleted
           AND ProfilePicture IS NOT NULL;
END
