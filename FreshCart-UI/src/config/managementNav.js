import { routes } from "./routes";

/** Every management screen: one job per route. `tab` is the key ManagementPage renders. */
export const managementScreens = [
  { tab: "overview", route: routes.management, icon: "grid", group: "overview" },
  { tab: "shops", route: routes.adminShops, icon: "store", group: "shop" },
  { tab: "branches", route: routes.adminBranches, icon: "pin", group: "shop" },
  { tab: "team", route: routes.adminTeam, icon: "users", group: "shop" },
  { tab: "readiness", route: routes.adminReadiness, icon: "shield", group: "shop" },
  { tab: "catalog", route: routes.adminProducts, icon: "package", group: "catalog" },
  { tab: "categories", route: routes.adminCategories, icon: "tag", group: "catalog", adminOnly: true },
  { tab: "inventory", route: routes.adminInventory, icon: "inbox", group: "catalog" },
  { tab: "shop-orders", route: routes.adminShopOrders, icon: "receipt", group: "sales" },
  { tab: "customer-orders", route: routes.adminOrders, icon: "bag", group: "sales", adminOnly: true },
  { tab: "returns", route: routes.adminReturns, icon: "refresh", group: "sales" },
  { tab: "support", route: routes.adminSupport, icon: "info", group: "sales" },
  { tab: "zones", route: routes.adminDeliveryZones, icon: "truck", group: "sales" },
  { tab: "slots", route: routes.adminDeliverySlots, icon: "clock", group: "sales" },
  { tab: "coupons", route: routes.adminCoupons, icon: "gift", group: "sales", couponRoles: true },
  { tab: "loyalty", route: routes.adminLoyalty, icon: "heart", group: "sales" },
  { tab: "tax", route: routes.adminTax, icon: "settings", group: "sales" },
  { tab: "reports", route: routes.adminReports, icon: "sliders", group: "insight" },
  { tab: "users", route: routes.adminUsers, icon: "user", group: "platform", adminOnly: true },
  { tab: "refunds", route: routes.adminRefunds, icon: "receipt", group: "platform", adminOnly: true },
  { tab: "disputes", route: routes.adminDisputes, icon: "alert", group: "platform", adminOnly: true },
  { tab: "reviews", route: routes.adminReviews, icon: "star", group: "platform", adminOnly: true },
  { tab: "review-visibility", route: routes.adminReviewVisibility, icon: "eye", group: "platform", adminOnly: true },
  { tab: "emails", route: routes.adminEmails, icon: "bell", group: "platform", adminOnly: true },
  { tab: "audit", route: routes.adminAudit, icon: "lock", group: "platform", adminOnly: true },
];

export const managementGroups = ["overview", "shop", "catalog", "sales", "insight", "platform"];

/** Screens the signed-in roles may open. The API remains the authority. */
export function visibleScreens(roles = []) {
  const isAdmin = roles.includes("PlatformAdmin");
  const canCoupons = isAdmin || roles.includes("ShopOwner");
  return managementScreens.filter(
    (screen) => (!screen.adminOnly || isAdmin) && (!screen.couponRoles || canCoupons),
  );
}

/** Legacy tab names and route prefixes that still map onto a screen. */
export function screenForRoute(route) {
  if (route.startsWith(routes.managedProductPrefix)) return "catalog";
  if (route.startsWith(routes.managedOrderPrefix)) return "customer-orders";
  return managementScreens.find((screen) => screen.route === route)?.tab || "";
}

export const legacyTabs = { delivery: "zones", "": "overview" };
