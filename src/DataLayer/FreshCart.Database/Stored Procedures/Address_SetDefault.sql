CREATE PROCEDURE dbo.Address_SetDefault
(
    @UserId UNIQUEIDENTIFIER,
    @AddressId UNIQUEIDENTIFIER,
    @UpdatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Addresses
    SET    IsDefault = CASE WHEN Id = @AddressId THEN 1 ELSE 0 END,
           UpdatedBy = @UpdatedBy,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  UserId = @UserId
           AND IsDeleted = @IsDeleted
           AND (Id = @AddressId
                OR IsDefault = 1);
    SELECT CAST (CASE WHEN EXISTS (SELECT 1
                                   FROM   dbo.Addresses
                                   WHERE  Id = @AddressId
                                          AND UserId = @UserId
                                          AND IsDeleted = @IsDeleted
                                          AND IsDefault = 1) THEN 1 ELSE 0 END AS BIT);
END
