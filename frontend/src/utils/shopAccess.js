export const shopDeskRoles = ["ShopOwner", "ShopStaff", "PlatformAdmin"];
export const hasShopDeskRole = (roles = []) =>
  roles.some((role) => shopDeskRoles.includes(role));
