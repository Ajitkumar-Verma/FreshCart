CREATE PROCEDURE dbo.Review_Create
(
    @Id UNIQUEIDENTIFIER,
    @ProductId UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER,
    @OrderItemId UNIQUEIDENTIFIER,
    @Rating TINYINT,
    @Comment NVARCHAR (1000)=NULL,
    @IsPublished BIT,
    @CreatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    INSERT  INTO dbo.Reviews (Id, ProductId, UserId, OrderItemId, Rating, Comment, IsPublished, CreatedBy)
    VALUES                  (@Id, @ProductId, @UserId, @OrderItemId, @Rating, @Comment, @IsPublished, @CreatedBy);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
