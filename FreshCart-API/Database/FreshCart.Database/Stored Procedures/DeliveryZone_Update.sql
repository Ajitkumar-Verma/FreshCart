CREATE PROCEDURE dbo.DeliveryZone_Update
(
    @Id UNIQUEIDENTIFIER,
    @ShopBranchId UNIQUEIDENTIFIER,
    @Name NVARCHAR (120),
    @PostalCode NVARCHAR (20),
    @DeliveryFee DECIMAL (10, 2),
    @MinimumOrder DECIMAL (10, 2),
    @IsActive BIT,
    @UpdatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.DeliveryZones
    SET    Name         = @Name,
           PostalCode   = @PostalCode,
           DeliveryFee  = @DeliveryFee,
           MinimumOrder = @MinimumOrder,
           IsActive     = @IsActive,
           UpdatedBy    = @UpdatedBy,
           UpdatedOn    = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND ShopBranchId = @ShopBranchId
           AND IsDeleted = @IsDeleted;

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
