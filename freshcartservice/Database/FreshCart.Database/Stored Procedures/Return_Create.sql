CREATE PROCEDURE dbo.Return_Create
(
    @Id UNIQUEIDENTIFIER,
    @OrderId UNIQUEIDENTIFIER,
    @ShopOrderId UNIQUEIDENTIFIER,
    @OrderItemId UNIQUEIDENTIFIER,
    @Quantity DECIMAL (10, 3),
    @EstimatedRefund DECIMAL (12, 2),
    @Reason NVARCHAR (500),
    @ActorUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    INSERT INTO dbo.ReturnRequests
    (
        Id,
        OrderId,
        ShopOrderId,
        OrderItemId,
        Quantity,
        EstimatedRefund,
        Reason,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @OrderId,
        @ShopOrderId,
        @OrderItemId,
        @Quantity,
        @EstimatedRefund,
        @Reason,
        @ActorUserId
    );
END
