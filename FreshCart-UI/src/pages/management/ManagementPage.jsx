import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { PageHeader } from "../../components/operations/PageHeader";
import { ShopReturnsPanel } from "../../components/orders/Returns";
import { ShopSupport } from "../../components/orders/Support";
import { legacyTabs, visibleScreens } from "../../config/managementNav";
import { routes } from "../../config/routes";
import { translate } from "../../translations";
import { AdminOrderPanel } from "./AdminOrderPanel";
import { AdminPanel } from "./AdminPanel";
import { AdminQueue } from "./AdminQueue";
import { AuditPanel } from "./AuditPanel";
import { BranchesPanel } from "./BranchesPanel";
import { CatalogPanel } from "./CatalogPanel";
import { CategoryManagementPage } from "./CategoryManagementPage";
import { CouponsPanel } from "./CouponsPanel";
import { DeliveryPanel } from "./DeliveryPanel";
import { InventoryPanel } from "./InventoryPanel";
import { ManagementOverview } from "./ManagementOverview";
import { OrderEmailsPanel } from "./OrderEmailsPanel";
import { ReadinessPanel } from "./ReadinessPanel";
import { ReviewVisibilityPanel } from "./ReviewVisibilityPanel";
import { SalesReportsPanel } from "./SalesReportsPanel";
import { ShopLoyaltyPanel } from "./ShopLoyaltyPanel";
import { ShopOrdersPanel } from "./ShopOrdersPanel";
import { ShopsPanel } from "./ShopsPanel";
import { ShopTeamPanel } from "./ShopTeamPanel";
import { TaxSettingsPanel } from "./TaxSettingsPanel";

/** Renders one management screen (chosen by the route) inside ManagementLayout. */
export function ManagementPage({ roles = [], initialTab = "", onNavigate }) {
  const isAdmin = roles.includes("PlatformAdmin");
  const requested = legacyTabs[initialTab] || initialTab || "overview";
  const allowed = visibleScreens(roles);
  const tab = allowed.some((screen) => screen.tab === requested) ? requested : "overview";
  const [shops, setShops] = useState([]);
  const [categories, setCategories] = useState([]);
  const [shopsLoaded, setShopsLoaded] = useState(false);
  const reload = async () => {
    try {
      const result = await allApi.shops.mine();
      const items = result.data || [];
      setShops(items);
      return items;
    } catch {
      setShops([]);
      return [];
    } finally {
      setShopsLoaded(true);
    }
  };
  const reloadCategories = async () => {
    try {
      const result = await allApi.categories.list();
      const items = result.data || [];
      setCategories(items);
      return items;
    } catch {
      setCategories([]);
      return [];
    }
  };
  useEffect(() => {
    reload();
    reloadCategories();
  }, [isAdmin]);

  const openCustomer = (id) => onNavigate(routes.managedOrderPrefix + id);
  const screens = {
    overview: <ManagementOverview shops={shops} isAdmin={isAdmin} onNavigate={onNavigate} />,
    users: <AdminPanel />,
    refunds: <AdminQueue kind="refunds" />,
    disputes: <AdminQueue kind="disputes" />,
    reviews: <AdminQueue kind="reviews" />,
    "review-visibility": <ReviewVisibilityPanel />,
    audit: <AuditPanel />,
    emails: <OrderEmailsPanel />,
    "customer-orders": <AdminOrderPanel onNavigate={onNavigate} />,
    readiness: <ReadinessPanel shops={shops} isAdmin={isAdmin} />,
    shops: <ShopsPanel isAdmin={isAdmin} shops={shops} reload={reload} loading={!shopsLoaded} />,
    branches: <BranchesPanel shops={shops} />,
    catalog: <CatalogPanel shops={shops} categories={categories} onNavigate={onNavigate} />,
    categories: <CategoryManagementPage roles={roles} embedded onChanged={reloadCategories} />,
    inventory: <InventoryPanel shops={shops} />,
    zones: <DeliveryPanel shops={shops} kind="zones" />,
    slots: <DeliveryPanel shops={shops} kind="slots" />,
    tax: <TaxSettingsPanel shops={shops} />,
    "shop-orders": <ShopOrdersPanel shops={shops} isAdmin={isAdmin} onOpenCustomer={openCustomer} />,
    support: <ShopSupport shops={shops} />,
    returns: <ShopReturnsPanel shops={shops} />,
    team: <ShopTeamPanel shops={shops} isAdmin={isAdmin} />,
    loyalty: <ShopLoyaltyPanel shops={shops} />,
    reports: <SalesReportsPanel shops={shops} isAdmin={isAdmin} />,
    coupons: <CouponsPanel shops={shops} isAdmin={isAdmin} />,
  };
  return (
    <section className="section mgmt-screen">
      <PageHeader
        eyebrow={tab === "overview" ? translate(isAdmin ? "mgmt.eyebrow.admin" : "mgmt.eyebrow.desk") : undefined}
        title={translate("mgmt.nav." + tab)}
        description={translate("mgmt.desc." + tab)}
      />
      {screens[tab]}
    </section>
  );
}
