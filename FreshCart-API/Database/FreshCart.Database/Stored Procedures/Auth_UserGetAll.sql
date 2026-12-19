CREATE PROCEDURE dbo.Auth_UserGetAll
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   Id,
             Email,
             DisplayName,
             PhoneNumber,
             CreatedOn,
             UpdatedOn
    FROM     dbo.Users
    WHERE    IsDeleted = @IsDeleted
    ORDER BY CreatedOn DESC, Id;
END
