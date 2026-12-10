CREATE PROCEDURE dbo.Review_SetPublished
(
    @ReviewId UNIQUEIDENTIFIER,
    @IsPublished BIT,
    @UpdatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Reviews
    SET    IsPublished = @IsPublished,
           UpdatedBy   = @UpdatedBy,
           UpdatedOn   = SYSUTCDATETIME()
    WHERE  Id = @ReviewId
           AND IsDeleted = @IsDeleted;
    SELECT Id,
           ProductId,
           UserId,
           OrderItemId,
           Rating,
           Comment,
           IsPublished,
           CreatedOn
    FROM   dbo.Reviews
    WHERE  Id = @ReviewId
           AND IsDeleted = @IsDeleted;
END
