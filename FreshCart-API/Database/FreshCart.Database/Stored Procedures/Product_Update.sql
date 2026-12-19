CREATE PROCEDURE dbo.Product_Update
(
    @ProductId UNIQUEIDENTIFIER,
    @CategoryId UNIQUEIDENTIFIER,
    @Name NVARCHAR (180),
    @IsActive BIT,
    @UpdatedBy UNIQUEIDENTIFIER,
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

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Products
    SET    CategoryId             = @CategoryId,
           Name                   = @Name,
           Description            = @Description,
           Origin                 = @Origin,
           Season                 = @Season,
           Grade                  = @Grade,
           PackedOn               = @PackedOn,
           StorageInstructions    = @StorageInstructions,
           CertificationName      = @CertificationName,
           CertificationReference = @CertificationReference,
           IsActive               = @IsActive,
           UpdatedBy              = @UpdatedBy,
           UpdatedOn              = SYSUTCDATETIME()
    WHERE  Id = @ProductId
           AND IsDeleted = @IsDeleted;
END
