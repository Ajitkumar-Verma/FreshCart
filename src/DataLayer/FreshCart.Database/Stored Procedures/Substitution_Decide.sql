CREATE PROCEDURE dbo.Substitution_Decide
(
    @Id UNIQUEIDENTIFIER,
    @Status TINYINT,
    @ActorUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.SubstitutionProposals
    SET    Status    = @Status,
           DecidedBy = @ActorUserId,
           DecidedOn = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND Status = 0
           AND @Status IN (1, 2);
    SELECT CONVERT (BIT, CASE WHEN @@ROWCOUNT = 1 THEN 1 ELSE 0 END);
END
