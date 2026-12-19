CREATE PROCEDURE dbo.Address_GetById
(
    @UserId UNIQUEIDENTIFIER,
    @AddressId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT Id,
           [Label],
           RecipientName,
           Phone,
           AddressLine,
           City,
           PostalCode,
           StateCode,
           DeliveryInstructions,
           IsDefault
    FROM   dbo.Addresses
    WHERE  Id = @AddressId
           AND UserId = @UserId
           AND IsDeleted = @IsDeleted;
END
