CREATE PROCEDURE dbo.OrderDispute_GetById
(
    @DisputeId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IsDeleted AS BIT = 0;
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
