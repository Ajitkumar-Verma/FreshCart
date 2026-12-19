CREATE PROCEDURE dbo.OrderDispute_Create
(
    @Id UNIQUEIDENTIFIER,
    @OrderId UNIQUEIDENTIFIER,
    @RaisedByUserId UNIQUEIDENTIFIER,
    @Reason NVARCHAR (500),
    @CreatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    INSERT  INTO dbo.OrderDisputes (Id, OrderId, RaisedByUserId, Reason, CreatedBy)
    VALUES                        (@Id, @OrderId, @RaisedByUserId, @Reason, @CreatedBy);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
