CREATE PROCEDURE dbo.ShopOrder_Create
(
    @Id UNIQUEIDENTIFIER,
    @OrderId UNIQUEIDENTIFIER,
    @ShopId UNIQUEIDENTIFIER,
    @ShopBranchId UNIQUEIDENTIFIER,
    @DeliverySlotId UNIQUEIDENTIFIER,
    @DeliveryDate DATE,
    @DeliveryFee DECIMAL (10, 2),
    @CreatedBy UNIQUEIDENTIFIER,
    @DeliveryInstructions NVARCHAR (500)=NULL,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    DECLARE @Capacity AS INT;
    SELECT @Capacity = Capacity
    FROM   dbo.DeliverySlots WITH (UPDLOCK, HOLDLOCK)
    WHERE  Id = @DeliverySlotId
           AND ShopBranchId = @ShopBranchId
           AND IsActive = 1
           AND IsDeleted = @IsDeleted;
    IF @Capacity IS NULL
       OR @DeliveryDate < CONVERT (DATE, SYSUTCDATETIME())
        THROW 51020, 'The selected delivery slot is unavailable.', 1;
    IF (SELECT COUNT_BIG(*)
        FROM   dbo.ShopOrders
        WHERE  DeliverySlotId = @DeliverySlotId
               AND DeliveryDate = @DeliveryDate
               AND Status <> 6
               AND IsDeleted = @IsDeleted) >= @Capacity
        THROW 51021, 'The selected delivery slot has reached capacity.', 1;
    INSERT  INTO dbo.ShopOrders (Id, OrderId, ShopId, ShopBranchId, DeliverySlotId, DeliveryDate, DeliveryFee, DeliveryInstructions, CreatedBy)
    VALUES                     (@Id, @OrderId, @ShopId, @ShopBranchId, @DeliverySlotId, @DeliveryDate, @DeliveryFee, @DeliveryInstructions, @CreatedBy);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
