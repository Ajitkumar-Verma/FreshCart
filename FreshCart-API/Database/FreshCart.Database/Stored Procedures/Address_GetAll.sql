CREATE PROCEDURE dbo.Address_GetAll
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   Id,
             [Label],
             RecipientName,
             Phone,
             AddressLine,
             City,
             PostalCode,
             StateCode,
             DeliveryInstructions,
             IsDefault
    FROM     dbo.Addresses
    WHERE    UserId = @UserId
             AND IsDeleted = @IsDeleted
    ORDER BY IsDefault DESC, CreatedOn DESC;
END
