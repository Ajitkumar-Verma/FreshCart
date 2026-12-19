CREATE PROCEDURE dbo.Address_Update
(
    @UserId UNIQUEIDENTIFIER,
    @AddressId UNIQUEIDENTIFIER,
    @Label NVARCHAR (60),
    @RecipientName NVARCHAR (160),
    @Phone NVARCHAR (30),
    @AddressLine NVARCHAR (300),
    @City NVARCHAR (100),
    @PostalCode NVARCHAR (20),
    @StateCode NVARCHAR (2)=NULL,
    @DeliveryInstructions NVARCHAR (500)=NULL,
    @UpdatedBy UNIQUEIDENTIFIER=NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Addresses
    SET    [Label]              = @Label,
           RecipientName        = @RecipientName,
           Phone                = @Phone,
           AddressLine          = @AddressLine,
           City                 = @City,
           PostalCode           = @PostalCode,
           StateCode            = @StateCode,
           DeliveryInstructions = @DeliveryInstructions,
           UpdatedBy            = @UpdatedBy,
           UpdatedOn            = SYSUTCDATETIME()
    WHERE  Id = @AddressId
           AND UserId = @UserId
           AND IsDeleted = @IsDeleted;
END
