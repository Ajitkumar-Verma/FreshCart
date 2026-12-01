CREATE PROCEDURE dbo.Review_GetById
    @ReviewId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, ProductId, UserId, OrderItemId, Rating, Comment, IsPublished, CreatedOn
    FROM dbo.Reviews
    WHERE Id = @ReviewId
      AND IsDeleted = 0;
END;
