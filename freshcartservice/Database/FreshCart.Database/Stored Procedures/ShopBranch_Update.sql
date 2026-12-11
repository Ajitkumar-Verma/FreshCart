CREATE PROCEDURE dbo.ShopBranch_Update
(
    @Id UNIQUEIDENTIFIER,
    @ShopId UNIQUEIDENTIFIER,
    @Name NVARCHAR (120),
    @AddressLine NVARCHAR (250),
    @City NVARCHAR (100),
    @PostalCode NVARCHAR (20),
    @Latitude DECIMAL (9, 6)=NULL,
    @Longitude DECIMAL (9, 6)=NULL,
    @IsActive BIT,
    @UpdatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.ShopBranches
    SET    Name        = @Name,
           AddressLine = @AddressLine,
           City        = @City,
           PostalCode  = @PostalCode,
           Latitude    = @Latitude,
           Longitude   = @Longitude,
           IsActive    = @IsActive,
           UpdatedBy   = @UpdatedBy,
           UpdatedOn   = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND ShopId = @ShopId
           AND IsDeleted = @IsDeleted;

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
