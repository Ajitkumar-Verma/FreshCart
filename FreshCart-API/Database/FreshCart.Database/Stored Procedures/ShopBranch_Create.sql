CREATE PROCEDURE dbo.ShopBranch_Create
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
    @CreatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    INSERT  INTO dbo.ShopBranches (Id, ShopId, Name, AddressLine, City, PostalCode, Latitude, Longitude, IsActive, CreatedBy)
    VALUES                       (@Id, @ShopId, @Name, @AddressLine, @City, @PostalCode, @Latitude, @Longitude, @IsActive, @CreatedBy);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
