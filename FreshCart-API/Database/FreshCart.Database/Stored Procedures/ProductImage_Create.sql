CREATE PROCEDURE dbo.ProductImage_Create
(
    @Id UNIQUEIDENTIFIER,
    @ProductId UNIQUEIDENTIFIER,
    @ImageUrl NVARCHAR (2048),
    @AltText NVARCHAR (250)=NULL,
    @SortOrder INT,
    @CreatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    INSERT  INTO dbo.ProductImages (Id, ProductId, ImageUrl, AltText, SortOrder, CreatedBy)
    VALUES                        (@Id, @ProductId, @ImageUrl, @AltText, @SortOrder, @CreatedBy);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
