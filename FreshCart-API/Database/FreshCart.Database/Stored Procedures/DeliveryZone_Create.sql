CREATE PROCEDURE dbo.DeliveryZone_Create
(
    @Id UNIQUEIDENTIFIER,
    @ShopBranchId UNIQUEIDENTIFIER,
    @Name NVARCHAR (120),
    @PostalCode NVARCHAR (20),
    @DeliveryFee DECIMAL (10, 2),
    @MinimumOrder DECIMAL (10, 2),
    @IsActive BIT,
    @CreatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    INSERT  INTO dbo.DeliveryZones (Id, ShopBranchId, Name, PostalCode, DeliveryFee, MinimumOrder, IsActive, CreatedBy)
    VALUES                        (@Id, @ShopBranchId, @Name, @PostalCode, @DeliveryFee, @MinimumOrder, @IsActive, @CreatedBy);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
