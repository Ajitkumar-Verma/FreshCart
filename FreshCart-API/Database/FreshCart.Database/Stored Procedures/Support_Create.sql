CREATE PROCEDURE dbo.Support_Create
(
    @Id UNIQUEIDENTIFIER,
    @OrderId UNIQUEIDENTIFIER,
    @ShopOrderId UNIQUEIDENTIFIER,
    @Subject NVARCHAR (200),
    @ActorUserId UNIQUEIDENTIFIER,
    @OrderItemId UNIQUEIDENTIFIER=NULL,
    @IssueType TINYINT=NULL,
    @AffectedQuantity DECIMAL (10, 3)=NULL,
    @ProductName NVARCHAR (180)=NULL,
    @UnitName NVARCHAR (40)=NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT  dbo.SupportCases
    (
        Id,
        OrderId,
        ShopOrderId,
        Subject,
        CreatedBy,
        OrderItemId,
        IssueType,
        AffectedQuantity,
        ProductName,
        UnitName
    )
    VALUES
    (
        @Id,
        @OrderId,
        @ShopOrderId,
        @Subject,
        @ActorUserId,
        @OrderItemId,
        @IssueType,
        @AffectedQuantity,
        @ProductName,
        @UnitName
    );
END
