CREATE PROCEDURE dbo.Review_SoftDelete
(
    @ReviewId UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.Reviews
    SET    IsDeleted   = 1,
           IsPublished = 0,
           DeletedBy   = @UserId,
           DeletedAt   = SYSUTCDATETIME(),
           UpdatedBy   = @UserId,
           UpdatedOn   = SYSUTCDATETIME()
    WHERE  Id = @ReviewId
           AND UserId = @UserId
           AND IsDeleted = @IsDeleted;
    SET @Succeeded = CAST (CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END
