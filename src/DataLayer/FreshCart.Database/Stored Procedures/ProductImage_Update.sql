CREATE PROCEDURE dbo.ProductImage_Update
(
    @Id UNIQUEIDENTIFIER,
    @ProductId UNIQUEIDENTIFIER,
    @ImageUrl NVARCHAR (2048),
    @AltText NVARCHAR (250)=NULL,
    @SortOrder INT,
    @UpdatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.ProductImages
    SET    ImageUrl  = @ImageUrl,
           AltText   = @AltText,
           SortOrder = @SortOrder,
           UpdatedBy = @UpdatedBy,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND ProductId = @ProductId
           AND IsDeleted = @IsDeleted;

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
