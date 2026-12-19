CREATE PROCEDURE dbo.Loyalty_Append
(
    @Id UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER,
    @OrderId UNIQUEIDENTIFIER,
    @OrderNumber NVARCHAR (32),
    @Kind TINYINT,
    @Points INT,
    @NoteCode NVARCHAR (80),
    @CreatedBy UNIQUEIDENTIFIER=NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT  dbo.LoyaltyLedger
    (
        Id,
        UserId,
        OrderId,
        OrderNumber,
        Kind,
        Points,
        NoteCode,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @UserId,
        @OrderId,
        @OrderNumber,
        @Kind,
        @Points,
        @NoteCode,
        @CreatedBy
    );
END
