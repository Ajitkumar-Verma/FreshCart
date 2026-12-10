import { ShopLoyaltyPanel } from "./management/ShopLoyaltyPanel";
import { ShopSupport } from "../features/Support";
import { ShopReturnsPanel } from "../features/Returns";
import { ReadinessPanel } from "./ReadinessPanel";
import { TaxSettingsPanel } from "./TaxSettingsPanel";
import { AdminOrderPanel } from "./AdminOrderPanel";
import { routes } from "../constants/routes";
import { ShopOrdersPanel } from "./ShopOrdersPanel";
import { ShopTeamPanel } from "./ShopTeamPanel";
import { SalesReportsPanel } from "./SalesReportsPanel";
import { OrderEmailsPanel } from "./OrderEmailsPanel";
import { useEffect, useMemo, useState } from "react";
import { allApi } from "../apis/allApi";
import { CategoryManagementPage } from "./CategoryManagementPage";
import { ShopsPanel } from "./management/ShopsPanel";
import { CatalogPanel } from "./management/CatalogPanel";
import { InventoryPanel } from "./management/InventoryPanel";
import { DeliveryPanel } from "./management/DeliveryPanel";
import { CouponsPanel } from "./management/CouponsPanel";
import { AdminPanel } from "./management/AdminPanel";
import { AdminQueue } from "./management/AdminQueue";
import { AuditPanel } from "./management/AuditPanel";
export function ManagementPage({ roles = [], initialTab = "", onNavigate }) {
  const isAdmin = roles.includes("PlatformAdmin");
  const [tab, setTab] = useState(initialTab || (isAdmin ? "users" : "shops"));
  const [shops, setShops] = useState([]);
  const [categories, setCategories] = useState([]);
  const reload = async () => {
    try {
      const result = await allApi.shops.mine();
      const items = result.data || [];
      setShops(items);
      return items;
    } catch {
      setShops([]);
      return [];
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
  const canManageCoupons = isAdmin || roles.includes("ShopOwner");
  const tabs = useMemo(
    () => [
      ...(isAdmin
        ? [
            ["users", "Users"],
            ["refunds", "Refunds"],
            ["disputes", "Disputes"],
            ["reviews", "Moderation"],
            ["audit", "Audit logs"],
            ["emails", "Order emails"],
            ["customer-orders", "Customer orders"],
          ]
        : []),
      ["shops", "Shops & branches"],
      ["readiness", "Setup readiness"],
      ["catalog", "Products & media"],
      ...(isAdmin ? [["categories", "Categories"]] : []),
      ["inventory", "Inventory"],
      ["delivery", "Delivery"],
      ["tax", "GST settings"],
      ["shop-orders", "Shop orders"],
      ["support", "Customer support"],
      ["returns", "Returns"],
      ["team", "Team"],
      ["loyalty", "Loyalty & rewards"],
      ["reports", "Sales reports"],
      ...(canManageCoupons ? [["coupons", "Coupons"]] : []),
    ],
    [isAdmin, canManageCoupons],
  );
  return (
    <section className="section">
      <p className="eyebrow">
        {isAdmin ? "PLATFORM CONTROL" : "SHOP OPERATIONS"}
      </p>
      <h1>{isAdmin ? "Admin centre." : "Your shop desk."}</h1>
      <div className="tabs workflow-tabs">
        {tabs.map(([key, title]) => (
          <button
            key={key}
            className={tab === key ? "tab--active" : ""}
            onClick={() => setTab(key)}
          >
            {title}
          </button>
        ))}
      </div>
      {tab === "users" && isAdmin && <AdminPanel />}
      {["refunds", "disputes", "reviews"].includes(tab) && isAdmin && (
        <AdminQueue kind={tab} />
      )}
      {tab === "audit" && isAdmin && <AuditPanel />}
      {tab === "emails" && isAdmin && <OrderEmailsPanel />}
      {tab === "customer-orders" && isAdmin && (
        <AdminOrderPanel onNavigate={onNavigate} />
      )}
      {tab === "readiness" && (
        <ReadinessPanel shops={shops} isAdmin={isAdmin} />
      )}
      {tab === "shops" && (
        <ShopsPanel isAdmin={isAdmin} shops={shops} reload={reload} />
      )}
      {tab === "catalog" && (
        <CatalogPanel
          shops={shops}
          categories={categories}
          onNavigate={onNavigate}
        />
      )}
      {tab === "categories" && isAdmin && (
        <CategoryManagementPage
          roles={roles}
          embedded
          onChanged={reloadCategories}
        />
      )}
      {tab === "inventory" && <InventoryPanel shops={shops} />}
      {tab === "delivery" && <DeliveryPanel shops={shops} />}
      {tab === "tax" && <TaxSettingsPanel shops={shops} />}
      {tab === "shop-orders" && (
        <ShopOrdersPanel
          shops={shops}
          isAdmin={isAdmin}
          onOpenCustomer={(id) => onNavigate(routes.managedOrderPrefix + id)}
        />
      )}
      {tab === "support" && <ShopSupport shops={shops} />}
      {tab === "returns" && <ShopReturnsPanel shops={shops} />}
      {tab === "team" && <ShopTeamPanel shops={shops} isAdmin={isAdmin} />}
      {tab === "loyalty" && <ShopLoyaltyPanel shops={shops} />}
      {tab === "reports" && (
        <SalesReportsPanel shops={shops} isAdmin={isAdmin} />
      )}
      {tab === "coupons" && canManageCoupons && (
        <CouponsPanel shops={shops} isAdmin={isAdmin} />
      )}
    </section>
  );
}
