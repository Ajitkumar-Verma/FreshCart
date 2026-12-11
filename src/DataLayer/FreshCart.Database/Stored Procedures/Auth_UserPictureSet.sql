CREATE PROCEDURE dbo.Auth_UserPictureSet
(
    @UserId UNIQUEIDENTIFIER,
    @Content VARBINARY (MAX)=NULL,
    @ContentType VARCHAR (32)=NULL,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.Users
    SET    ProfilePicture            = @Content,
           ProfilePictureContentType = @ContentType,
           UpdatedBy                 = @UserId,
           UpdatedOn                 = SYSUTCDATETIME()
    WHERE  Id = @UserId
           AND IsDeleted = @IsDeleted;
    SET @Succeeded = CAST (CASE WHEN @@ROWCOUNT = 1 THEN 1 ELSE 0 END AS BIT);
END
