CREATE PROCEDURE dbo.Address_SoftDelete
(
    @UserId UNIQUEIDENTIFIER,
    @AddressId UNIQUEIDENTIFIER,
    @DeletedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Addresses
    SET    IsDeleted = 1,
           DeletedBy = @DeletedBy,
           DeletedAt = SYSUTCDATETIME(),
           UpdatedBy = @DeletedBy,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @AddressId
           AND UserId = @UserId
           AND IsDeleted = @IsDeleted;
    SELECT CAST (CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END
