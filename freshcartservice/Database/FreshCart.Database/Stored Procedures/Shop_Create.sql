CREATE PROCEDURE dbo.Shop_Create
(
    @Id UNIQUEIDENTIFIER,
    @Name NVARCHAR (160),
    @Slug NVARCHAR (180),
    @Description NVARCHAR (1000)=NULL,
    @OwnerUserId UNIQUEIDENTIFIER,
    @CreatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    INSERT  INTO dbo.Shops (Id, Name, Slug, Description, OwnerUserId, CreatedBy)
    VALUES                (@Id, @Name, @Slug, @Description, @OwnerUserId, @CreatedBy);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
