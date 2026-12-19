CREATE PROCEDURE dbo.Return_Update
(
    @Id UNIQUEIDENTIFIER,
    @Status TINYINT,
    @Note NVARCHAR (500),
    @RefundId UNIQUEIDENTIFIER,
    @ActorUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.ReturnRequests
    SET    Status    = @Status,
           Note      = @Note,
           RefundId  = COALESCE (@RefundId, RefundId),
           UpdatedBy = @ActorUserId,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND IsDeleted = @IsDeleted;
END
