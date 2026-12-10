namespace FreshCart.Repository;
public static class AuthProcedures
{
    public const string UserPictureGet = "dbo.Auth_UserPictureGet";
    public const string UserPictureSet = "dbo.Auth_UserPictureSet";
    public const string UserPasswordUpdate = "dbo.Auth_UserPasswordUpdate";
    public const string RefreshTokenRevokeAll = "dbo.Auth_RefreshTokenRevokeAll";
    public const string RefreshTokenGetActive = "dbo.Auth_RefreshTokenGetActive";
    public const string RefreshTokenCreate = "dbo.Auth_RefreshTokenCreate";
    public const string RefreshTokenRevoke = "dbo.Auth_RefreshTokenRevoke";
    public const string UserGetByEmail = "dbo.Auth_UserGetByEmail";
    public const string UserGetById = "dbo.Auth_UserGetById";
    public const string UserGetAccountById = "dbo.Auth_UserGetAccountById";
    public const string UserGetRoles = "dbo.Auth_UserGetRoles";
    public const string RoleGetByNormalizedName = "dbo.Auth_RoleGetByNormalizedName";
    public const string UserHasActiveRole = "dbo.Auth_UserHasActiveRole";
    public const string UserCreate = "dbo.Auth_UserCreate";
    public const string UserRoleCreate = "dbo.Auth_UserRoleCreate";
    public const string UserGetAll = "dbo.Auth_UserGetAll";
    public const string UserGetRoleAssignments = "dbo.Auth_UserGetRoleAssignments";
    public const string UserGetActiveRoleUserCount = "dbo.Auth_UserGetActiveRoleUserCount";
    public const string UserUpdate = "dbo.Auth_UserUpdate";
    public const string UserSoftDelete = "dbo.Auth_UserSoftDelete";
}
