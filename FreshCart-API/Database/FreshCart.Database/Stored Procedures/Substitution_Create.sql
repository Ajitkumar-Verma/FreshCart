CREATE PROCEDURE dbo.Substitution_Create
(
    @Id UNIQUEIDENTIFIER,
    @ShopOrderId UNIQUEIDENTIFIER,
    @OrderItemId UNIQUEIDENTIFIER,
    @ProductVariantId UNIQUEIDENTIFIER,
    @OriginalProductName NVARCHAR (180),
    @ProductName NVARCHAR (180),
    @UnitName NVARCHAR (40),
    @Quantity DECIMAL (10, 3),
    @UnitPrice DECIMAL (10, 2),
    @Reason NVARCHAR (500),
    @ActorUserId UNIQUEIDENTIFIER,
    @PreviousGrandTotal DECIMAL (12, 2),
    @ProposedGrandTotal DECIMAL (12, 2),
    @GstRate DECIMAL (5, 2),
    @HsnCode NVARCHAR (8)=NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT  dbo.SubstitutionProposals
    (
        Id,
        ShopOrderId,
        OrderItemId,
        ProductVariantId,
        OriginalProductName,
        ProductName,
        UnitName,
        Quantity,
        UnitPrice,
        Reason,
        CreatedBy,
        PreviousGrandTotal,
        ProposedGrandTotal,
        GstRate,
        HsnCode
    )
    VALUES
    (
        @Id,
        @ShopOrderId,
        @OrderItemId,
        @ProductVariantId,
        @OriginalProductName,
        @ProductName,
        @UnitName,
        @Quantity,
        @UnitPrice,
        @Reason,
        @ActorUserId,
        @PreviousGrandTotal,
        @ProposedGrandTotal,
        @GstRate,
        @HsnCode
    );
END
