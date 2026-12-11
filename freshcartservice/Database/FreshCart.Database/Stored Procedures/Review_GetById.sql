CREATE PROCEDURE dbo.Review_GetById
(
    @ReviewId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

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
