CREATE PROCEDURE dbo.ShopOrder_Create
    @Id UNIQUEIDENTIFIER,
    @OrderId UNIQUEIDENTIFIER,
    @ShopId UNIQUEIDENTIFIER,
    @ShopBranchId UNIQUEIDENTIFIER,
    @DeliverySlotId UNIQUEIDENTIFIER,
    @DeliveryDate DATE,
    @DeliveryFee DECIMAL(10,2),
    @CreatedBy UNIQUEIDENTIFIER,
    @DeliveryInstructions NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Capacity INT;
    SELECT @Capacity = Capacity
    FROM dbo.DeliverySlots WITH (UPDLOCK, HOLDLOCK)
    WHERE Id = @DeliverySlotId
      AND ShopBranchId = @ShopBranchId
      AND IsActive = 1
      AND IsDeleted = 0;

    IF @Capacity IS NULL OR @DeliveryDate < CONVERT(date, SYSUTCDATETIME())
        THROW 51020, 'The selected delivery slot is unavailable.', 1;

    IF (SELECT COUNT_BIG(*)
        FROM dbo.ShopOrders
        WHERE DeliverySlotId = @DeliverySlotId
          AND DeliveryDate = @DeliveryDate
          AND Status <> 6
          AND IsDeleted = 0) >= @Capacity
        THROW 51021, 'The selected delivery slot has reached capacity.', 1;

    INSERT INTO dbo.ShopOrders
    (
        Id, OrderId, ShopId, ShopBranchId, DeliverySlotId, DeliveryDate, DeliveryFee, DeliveryInstructions, CreatedBy
    )
    VALUES
    (
        @Id, @OrderId, @ShopId, @ShopBranchId, @DeliverySlotId, @DeliveryDate, @DeliveryFee, @DeliveryInstructions, @CreatedBy
    );

    SELECT Id
    FROM dbo.ShopOrders
    WHERE Id = @Id;
END;
