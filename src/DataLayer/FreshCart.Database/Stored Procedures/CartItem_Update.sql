CREATE PROCEDURE dbo.CartItem_Update
(
    @ItemId UNIQUEIDENTIFIER,
    @Quantity DECIMAL (10, 3),
    @UpdatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.CartItems
    SET    Quantity  = @Quantity,
           IsDeleted = @IsDeleted,
           DeletedBy = NULL,
           DeletedAt = NULL,
           UpdatedBy = @UpdatedBy,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @ItemId;
END
