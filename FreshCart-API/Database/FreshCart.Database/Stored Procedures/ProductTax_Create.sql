CREATE PROCEDURE dbo.ProductTax_Create
(
    @ProductId UNIQUEIDENTIFIER,
    @HsnCode NVARCHAR (8),
    @GstRate DECIMAL (5, 2),
    @ActorUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.ProductTaxSettings
    (
        ProductId,
        HsnCode,
        GstRate,
        CreatedBy
    )
    VALUES
    (
        @ProductId,
        @HsnCode,
        @GstRate,
        @ActorUserId
    );
END;
