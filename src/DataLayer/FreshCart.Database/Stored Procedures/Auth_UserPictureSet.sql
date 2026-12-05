CREATE PROCEDURE dbo.Auth_UserPictureSet
    @UserId UNIQUEIDENTIFIER,
    @Content VARBINARY(MAX) = NULL,
    @ContentType VARCHAR(32) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.AspNetUsers
    SET ProfilePicture = @Content,
        ProfilePictureContentType = @ContentType,
        UpdatedBy = @UserId,
        UpdatedOn = SYSUTCDATETIME()
    WHERE Id = @UserId AND IsDeleted = 0;

    SELECT CAST(CASE WHEN @@ROWCOUNT = 1 THEN 1 ELSE 0 END AS BIT);
END;
