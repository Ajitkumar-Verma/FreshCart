CREATE PROCEDURE dbo.Substitution_Decide
(
    @Id UNIQUEIDENTIFIER,
    @Status TINYINT,
    @ActorUserId UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    UPDATE dbo.SubstitutionProposals
    SET    Status    = @Status,
           DecidedBy = @ActorUserId,
           DecidedOn = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND Status = 0
           AND @Status IN (1, 2);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT = 1 THEN 1 ELSE 0 END);
END
