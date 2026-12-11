CREATE PROCEDURE dbo.Review_SetPublished
(
    @ReviewId UNIQUEIDENTIFIER,
    @IsPublished BIT,
    @UpdatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.Reviews
    SET    IsPublished = @IsPublished,
           UpdatedBy   = @UpdatedBy,
           UpdatedOn   = SYSUTCDATETIME()
    WHERE  Id = @ReviewId
           AND IsDeleted = @IsDeleted;

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
