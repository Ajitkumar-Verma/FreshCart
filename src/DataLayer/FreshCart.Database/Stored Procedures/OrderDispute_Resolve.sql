CREATE PROCEDURE dbo.OrderDispute_Resolve
(
    @DisputeId UNIQUEIDENTIFIER,
    @Status TINYINT,
    @Resolution NVARCHAR (1000),
    @ResolvedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.OrderDisputes
    SET    Status     = @Status,
           Resolution = @Resolution,
           ResolvedBy = @ResolvedBy,
           ResolvedOn = SYSUTCDATETIME(),
           UpdatedBy  = @ResolvedBy,
           UpdatedOn  = SYSUTCDATETIME()
    WHERE  Id = @DisputeId
           AND IsDeleted = @IsDeleted
           AND Status IN (0, 1);
    IF @@ROWCOUNT = 0
        RETURN;
    SELECT Id,
           OrderId,
           RaisedByUserId,
           Reason,
           Status,
           Resolution,
           CreatedOn,
           ResolvedOn
    FROM   dbo.OrderDisputes
    WHERE  Id = @DisputeId
           AND IsDeleted = @IsDeleted;
END
