CREATE PROCEDURE dbo.OrderDispute_Resolve
(
    @DisputeId UNIQUEIDENTIFIER,
    @Status TINYINT,
    @Resolution NVARCHAR (1000),
    @ResolvedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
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

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
