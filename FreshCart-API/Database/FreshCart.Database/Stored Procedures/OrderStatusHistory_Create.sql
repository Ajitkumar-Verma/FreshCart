CREATE PROCEDURE dbo.OrderStatusHistory_Create
(
    @Id UNIQUEIDENTIFIER,
    @OrderId UNIQUEIDENTIFIER,
    @ShopOrderId UNIQUEIDENTIFIER=NULL,
    @Status TINYINT,
    @Note NVARCHAR (500)=NULL,
    @ChangedByUserId UNIQUEIDENTIFIER,
    @CustomerNote NVARCHAR (300)=NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.OrderStatusHistory
    (
        Id,
        OrderId,
        ShopOrderId,
        Status,
        Note,
        CustomerNote,
        ChangedByUserId,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @OrderId,
        @ShopOrderId,
        @Status,
        @Note,
        @CustomerNote,
        @ChangedByUserId,
        @ChangedByUserId
    );
END
