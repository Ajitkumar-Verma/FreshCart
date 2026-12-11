CREATE PROCEDURE dbo.Address_SetDefault
(
    @UserId UNIQUEIDENTIFIER,
    @AddressId UNIQUEIDENTIFIER,
    @UpdatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    IF NOT EXISTS (SELECT 1
                   FROM   dbo.Addresses WITH (UPDLOCK, HOLDLOCK)
                   WHERE  Id = @AddressId
                          AND UserId = @UserId
                          AND IsDeleted = @IsDeleted)
        BEGIN
            RETURN;
        END
    UPDATE dbo.Addresses
    SET    IsDefault = CASE WHEN Id = @AddressId THEN 1 ELSE 0 END,
           UpdatedBy = @UpdatedBy,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  UserId = @UserId
           AND IsDeleted = @IsDeleted
           AND (Id = @AddressId
                OR IsDefault = 1);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
