CREATE PROCEDURE dbo.Auth_RoleGetByNormalizedName
(
    @NormalizedName NVARCHAR (256)
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT Id
    FROM   dbo.Roles
    WHERE  NormalizedName = @NormalizedName
           AND IsDeleted = @IsDeleted;
END
