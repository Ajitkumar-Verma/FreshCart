CREATE PROCEDURE dbo.Product_Create
(
    @ProductId UNIQUEIDENTIFIER,
    @ShopId UNIQUEIDENTIFIER,
    @CategoryId UNIQUEIDENTIFIER,
    @Name NVARCHAR (180),
    @CreatedBy UNIQUEIDENTIFIER,
    @Description NVARCHAR (2000)=NULL,
    @Origin NVARCHAR (120)=NULL,
    @Season NVARCHAR (80)=NULL,
    @Grade NVARCHAR (80)=NULL,
    @PackedOn DATE=NULL,
    @StorageInstructions NVARCHAR (500)=NULL,
    @CertificationName NVARCHAR (120)=NULL,
    @CertificationReference NVARCHAR (160)=NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Products
    (
        Id,
        ShopId,
        CategoryId,
        Name,
        Description,
        Origin,
        Season,
        Grade,
        PackedOn,
        StorageInstructions,
        CertificationName,
        CertificationReference,
        CreatedBy
    )
    VALUES
    (
        @ProductId,
        @ShopId,
        @CategoryId,
        @Name,
        @Description,
        @Origin,
        @Season,
        @Grade,
        @PackedOn,
        @StorageInstructions,
        @CertificationName,
        @CertificationReference,
        @CreatedBy
    );
END
