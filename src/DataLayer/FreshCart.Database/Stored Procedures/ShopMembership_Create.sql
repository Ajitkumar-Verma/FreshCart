CREATE PROCEDURE dbo.ShopMembership_Create
(
    @Id UNIQUEIDENTIFIER,
    @ShopId UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER,
    @RoleName NVARCHAR (40),
    @CreatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    INSERT  INTO dbo.ShopMemberships (Id, ShopId, UserId, RoleName, IsActive, CreatedBy)
    VALUES                          (@Id, @ShopId, @UserId, @RoleName, 1, @CreatedBy);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
