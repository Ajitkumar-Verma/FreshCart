CREATE PROCEDURE dbo.Return_PolicyCreate
(
    @Id UNIQUEIDENTIFIER,
    @ShopId UNIQUEIDENTIFIER,
    @PolicyJson NVARCHAR (MAX),
    @ActorUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    INSERT INTO dbo.ReturnPolicies
    (
        Id,
        ShopId,
        PolicyJson,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @ShopId,
        @PolicyJson,
        @ActorUserId
    );
END
