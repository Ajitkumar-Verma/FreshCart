namespace FreshCart.Repository;
public static class MarketplaceProcedures
{
    public const string ShopMembershipSearchCandidates = "dbo.ShopMembership_SearchCandidates";
    public const string ShopGetApproved = "dbo.Shop_GetApproved";
    public const string ShopGetManaged = "dbo.Shop_GetManaged";
    public const string ShopGetById = "dbo.Shop_GetById";
    public const string ShopGetBySlug = "dbo.Shop_GetBySlug";
    public const string ShopCanManage = "dbo.Shop_CanManage";
    public const string ShopCanManageMemberships = "dbo.Shop_CanManageMemberships";
    public const string ShopCreate = "dbo.Shop_Create";
    public const string ShopUpdate = "dbo.Shop_Update";
    public const string ShopSetStatus = "dbo.Shop_SetStatus";
    public const string ShopSetPlatformFee = "dbo.Shop_SetPlatformFee";
    public const string ShopSoftDelete = "dbo.Shop_SoftDelete";
    public const string ShopBranchGetPublic = "dbo.ShopBranch_GetPublic";
    public const string ShopBranchGetById = "dbo.ShopBranch_GetById";
    public const string ShopBranchCreate = "dbo.ShopBranch_Create";
    public const string ShopBranchUpdate = "dbo.ShopBranch_Update";
    public const string ShopBranchSoftDelete = "dbo.ShopBranch_SoftDelete";
    public const string ShopMembershipGetByShop = "dbo.ShopMembership_GetByShop";
    public const string ShopMembershipGetById = "dbo.ShopMembership_GetById";
    public const string ShopMembershipExists = "dbo.ShopMembership_Exists";
    public const string ShopMembershipCreate = "dbo.ShopMembership_Create";
    public const string ShopMembershipUpdate = "dbo.ShopMembership_Update";
    public const string ShopMembershipSoftDelete = "dbo.ShopMembership_SoftDelete";
    public const string DeliveryZoneGetByPostalCode = "dbo.DeliveryZone_GetByPostalCode";
    public const string DeliveryZoneGetByBranch = "dbo.DeliveryZone_GetByBranch";
    public const string DeliveryZoneGetById = "dbo.DeliveryZone_GetById";
    public const string DeliveryZoneCreate = "dbo.DeliveryZone_Create";
    public const string DeliveryZoneUpdate = "dbo.DeliveryZone_Update";
    public const string DeliveryZoneSoftDelete = "dbo.DeliveryZone_SoftDelete";
    public const string DeliverySlotGetByBranch = "dbo.DeliverySlot_GetByBranch";
    public const string DeliverySlotGetAvailability = "dbo.DeliverySlot_GetAvailability";
    public const string DeliverySlotGetById = "dbo.DeliverySlot_GetById";
    public const string DeliverySlotCreate = "dbo.DeliverySlot_Create";
    public const string DeliverySlotUpdate = "dbo.DeliverySlot_Update";
    public const string DeliverySlotSoftDelete = "dbo.DeliverySlot_SoftDelete";
}
