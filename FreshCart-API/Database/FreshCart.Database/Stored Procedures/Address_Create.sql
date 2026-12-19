CREATE PROCEDURE dbo.Address_Create
(
    @AddressId UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER,
    @Label NVARCHAR (60),
    @RecipientName NVARCHAR (160),
    @Phone NVARCHAR (30),
    @AddressLine NVARCHAR (300),
    @City NVARCHAR (100),
    @PostalCode NVARCHAR (20),
    @StateCode NVARCHAR (2)=NULL,
    @DeliveryInstructions NVARCHAR (500)=NULL,
    @CreatedBy UNIQUEIDENTIFIER=NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Addresses
    (
        Id,
        UserId,
        [Label],
        RecipientName,
        Phone,
        AddressLine,
        City,
        PostalCode,
        StateCode,
        DeliveryInstructions,
        IsDefault,
        CreatedBy
    )
    VALUES
    (
        @AddressId,
        @UserId,
        @Label,
        @RecipientName,
        @Phone,
        @AddressLine,
        @City,
        @PostalCode,
        @StateCode,
        @DeliveryInstructions,
        0,
        @CreatedBy
    );
END
