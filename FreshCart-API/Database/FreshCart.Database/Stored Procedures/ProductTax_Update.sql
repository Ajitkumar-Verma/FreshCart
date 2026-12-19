CREATE PROCEDURE dbo.ProductTax_Update
(
    @ProductId UNIQUEIDENTIFIER,
    @HsnCode NVARCHAR (8),
    @GstRate DECIMAL (5, 2),
    @ActorUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.ProductTaxSettings
    SET    HsnCode   = @HsnCode,
           GstRate   = @GstRate,
           UpdatedBy = @ActorUserId,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  ProductId = @ProductId
           AND IsDeleted = @IsDeleted;
END;
