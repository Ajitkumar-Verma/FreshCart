CREATE PROCEDURE dbo.Support_Create
    @Id UNIQUEIDENTIFIER, @OrderId UNIQUEIDENTIFIER, @ShopOrderId UNIQUEIDENTIFIER, @Subject NVARCHAR (200), @ActorUserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    INSERT  dbo.SupportCases (Id, OrderId, ShopOrderId, Subject, CreatedBy)
    VALUES                  (@Id, @OrderId, @ShopOrderId, @Subject, @ActorUserId);
END;
