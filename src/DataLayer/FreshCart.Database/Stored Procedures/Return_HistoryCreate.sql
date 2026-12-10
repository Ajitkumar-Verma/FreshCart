CREATE PROCEDURE dbo.Return_HistoryCreate
(
    @Id UNIQUEIDENTIFIER,
    @ReturnId UNIQUEIDENTIFIER,
    @Status TINYINT,
    @Note NVARCHAR (500),
    @RefundId UNIQUEIDENTIFIER,
    @ActorUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT  dbo.ReturnHistory
    (
        Id,
        ReturnId,
        Status,
        Note,
        RefundId,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @ReturnId,
        @Status,
        @Note,
        @RefundId,
        @ActorUserId
    );
END
