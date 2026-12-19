CREATE PROCEDURE dbo.ProductAlert_GetState
(
    @ProductVariantId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM   dbo.ProductAlertState
    WHERE  ProductVariantId = @ProductVariantId;
END
