CREATE PROCEDURE dbo.Review_GetByOrderItem
(
    @UserId UNIQUEIDENTIFIER,
    @OrderItemId UNIQUEIDENTIFIER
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
    WHERE  UserId = @UserId
           AND OrderItemId = @OrderItemId
           AND IsDeleted = @IsDeleted;
END
