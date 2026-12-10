CREATE PROCEDURE dbo.OrderDispute_Create
(
    @Id UNIQUEIDENTIFIER,
    @OrderId UNIQUEIDENTIFIER,
    @RaisedByUserId UNIQUEIDENTIFIER,
    @Reason NVARCHAR (500),
    @CreatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.OrderDisputes
    (
        Id,
        OrderId,
        RaisedByUserId,
        Reason,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @OrderId,
        @RaisedByUserId,
        @Reason,
        @CreatedBy
    );
    SELECT Id,
           OrderId,
           RaisedByUserId,
           Reason,
           Status,
           Resolution,
           CreatedOn,
           ResolvedOn
    FROM   dbo.OrderDisputes
    WHERE  Id = @Id;
END
