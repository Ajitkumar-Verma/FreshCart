CREATE PROCEDURE dbo.ProductAlert_Delete
(
    @UserId UNIQUEIDENTIFIER,
    @ProductVariantId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE dbo.ProductAlerts
    WHERE  UserId = @UserId
           AND ProductVariantId = @ProductVariantId;
END
