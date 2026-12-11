CREATE PROCEDURE dbo.OrderDispute_GetPending
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   Id,
             OrderId,
             RaisedByUserId,
             Reason,
             Status,
             Resolution,
             CreatedOn,
             ResolvedOn
    FROM     dbo.OrderDisputes
    WHERE    IsDeleted = @IsDeleted
             AND Status IN (0, 1)
    ORDER BY CreatedOn;
END
