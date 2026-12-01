namespace FreshCart.Common.Constants;

public static class AppErrorCodes
{
    public const string Validation = "validation_error";
    public const string Unauthorized = "unauthorized";
    public const string Forbidden = "forbidden";
    public const string NotFound = "not_found";
    public const string Conflict = "conflict";
    public const string InternalError = "internal_error";
    public const string EmailRequired = "email_required";
    public const string DisplayNameRequired = "display_name_required";
    public const string PasswordTooShort = "password_too_short";
    public const string AccountExists = "account_exists";
    public const string InvalidCredentials = "invalid_credentials";
    public const string BootstrapKeyInvalid = "bootstrap_key_invalid";
    public const string BootstrapAlreadyUsed = "bootstrap_already_used";
    public const string RoleNotConfigured = "role_not_configured";
    public const string RoleAssignmentNotAllowed = "role_assignment_not_allowed";
    public const string CannotDeleteCurrentUser = "cannot_delete_current_user";
    public const string LastPlatformAdmin = "last_platform_admin";
    public const string ShopIdInvalid = "shop_id_invalid";
    public const string CategoryIdInvalid = "category_id_invalid";
    public const string CategoryInactive = "category_inactive";
    public const string CategoryAlreadyExists = "category_already_exists";
    public const string InventoryAlreadyExists = "inventory_already_exists";
    public const string DefaultVariantRequired = "default_variant_required";
    public const string DefaultVariantCannotDelete = "default_variant_cannot_delete";
    public const string ProductVariantSkuExists = "product_variant_sku_exists";
    public const string ProductIdInvalid = "product_id_invalid";
    public const string RequestSucceeded = "request_succeeded";
}
