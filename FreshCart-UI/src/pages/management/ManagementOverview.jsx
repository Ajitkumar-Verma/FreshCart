import { useEffect, useState } from "react";
import { adminApi } from "../../api/adminApi";
import { allApi } from "../../api/allApi";
import { shopApi } from "../../api/shopApi";
import { BarChart } from "../../components/operations/BarChart";
import { KpiCard } from "../../components/operations/KpiCard";
import { Card } from "../../components/Card";
import { EmptyState } from "../../components/EmptyState";
import { Button } from "../../components/Button";
import { routes } from "../../config/routes";
import { localDate, money } from "../../utils/format";
import { formatLocale, translate } from "../../translations";

const settled = (result) => (result.status === "fulfilled" ? result.value?.data : null);

/** Dashboard: sales, orders, low stock and pending approvals for the last 30 days. */
export function ManagementOverview({ shops, isAdmin, onNavigate }) {
  const [state, setState] = useState({ loading: true });
  const shopKey = shops.map((shop) => shop.id).join(",");

  useEffect(() => {
    let active = true;
    const start = `${localDate(-30)}T00:00:00Z`;
    const end = `${localDate()}T23:59:59.999Z`;
    setState({ loading: true });
    (async () => {
      const own = shops.slice(0, 8);
      const [platform, perShop, stock, refunds, disputes, reviews] = await Promise.all([
        isAdmin ? Promise.allSettled([adminApi.platformSales(start, end)]) : Promise.resolve([]),
        Promise.allSettled(own.map((shop) => shopApi.salesReport(shop.id, start, end))),
        Promise.allSettled(own.map((shop) => shopApi.lowStock(shop.id))),
        isAdmin ? Promise.allSettled([allApi.moderation.pendingRefunds()]) : Promise.resolve([]),
        isAdmin ? Promise.allSettled([allApi.moderation.pendingDisputes()]) : Promise.resolve([]),
        isAdmin ? Promise.allSettled([allApi.moderation.pendingReviews()]) : Promise.resolve([]),
      ]);
      if (!active) return;
      const shopSales = perShop.map(settled);
      const sales = isAdmin
        ? settled(platform[0] || { status: "rejected" })
        : shopSales.reduce(
            (sum, item) =>
              item
                ? {
                    orderCount: sum.orderCount + Number(item.orderCount || 0),
                    grossTotal: sum.grossTotal + Number(item.grossTotal || 0),
                    subtotal: sum.subtotal + Number(item.subtotal || 0),
                    deliveryFees: sum.deliveryFees + Number(item.deliveryFees || 0),
                    discounts: sum.discounts + Number(item.discounts || 0),
                    currencyCode: item.currencyCode || sum.currencyCode,
                  }
                : sum,
            { orderCount: 0, grossTotal: 0, subtotal: 0, deliveryFees: 0, discounts: 0, currencyCode: "" },
          );
      const count = (result) => (result[0] ? (settled(result[0]) || []).length : 0);
      setState({
        loading: false,
        sales,
        byShop: own.map((shop, index) => ({ label: shop.name, value: Number(shopSales[index]?.grossTotal || 0) })),
        lowStock: stock.reduce((sum, result) => sum + (settled(result)?.length || 0), 0),
        pendingShops: shops.filter((shop) => shop.status === 0).length,
        refunds: count(refunds),
        disputes: count(disputes),
        reviews: count(reviews),
        failed:
          perShop.some((r) => r.status === "rejected") ||
          stock.some((r) => r.status === "rejected") ||
          (isAdmin && !settled(platform[0] || { status: "rejected" })),
      });
    })();
    return () => {
      active = false;
    };
  }, [shopKey, isAdmin]);

  if (!state.loading && !shops.length && !isAdmin)
    return (
      <EmptyState title={translate("mgmt.overview.noShopsTitle")} hint={translate("mgmt.overview.noShopsHint")} icon="store">
        <Button onClick={() => onNavigate(routes.adminShops)}>{translate("mgmt.nav.shops")}</Button>
      </EmptyState>
    );

  const { loading, sales } = state;
  const currency = sales?.currencyCode || "INR";
  const pending = (state.pendingShops || 0) + (state.refunds || 0) + (state.disputes || 0) + (state.reviews || 0);
  const attention = [
    state.pendingShops > 0 && [routes.adminShops, "mgmt.overview.pendingShops", state.pendingShops],
    state.refunds > 0 && [routes.adminRefunds, "mgmt.overview.pendingRefunds", state.refunds],
    state.disputes > 0 && [routes.adminDisputes, "mgmt.overview.pendingDisputes", state.disputes],
    state.reviews > 0 && [routes.adminReviews, "mgmt.overview.pendingReviews", state.reviews],
    state.lowStock > 0 && [routes.adminInventory, "mgmt.overview.lowStockAttention", state.lowStock],
  ].filter(Boolean);
  const chart =
    state.byShop?.length > 1 && state.byShop.some((row) => row.value > 0)
      ? { title: translate("mgmt.overview.chartShops"), data: state.byShop }
      : sales && sales.orderCount > 0
        ? {
            title: translate("mgmt.overview.chartMix"),
            data: [
              { label: translate("mgmt.overview.items"), value: sales.subtotal },
              { label: translate("mgmt.overview.delivery"), value: sales.deliveryFees },
              { label: translate("mgmt.overview.discounts"), value: sales.discounts },
            ],
          }
        : null;
  return (
    <div className="mgmt-overview">
      {state.failed && <p className="muted" role="status">{translate("mgmt.overview.unavailable")}</p>}
      <div className="kpi-grid">
        <KpiCard
          icon="receipt"
          tone="success"
          loading={loading}
          label={translate("mgmt.overview.salesLabel")}
          value={sales ? money(sales.grossTotal, currency) : "—"}
          hint={sales?.orderCount ? translate("mgmt.overview.avgHint", { value: money(sales.grossTotal / sales.orderCount, currency) }) : undefined}
          onClick={() => onNavigate(routes.adminReports)}
        />
        <KpiCard
          icon="bag"
          tone="info"
          loading={loading}
          label={translate("mgmt.overview.ordersLabel")}
          value={sales ? Number(sales.orderCount || 0).toLocaleString(formatLocale()) : "—"}
          onClick={() => onNavigate(isAdmin ? routes.adminOrders : routes.adminShopOrders)}
        />
        <KpiCard
          icon="inbox"
          tone="warning"
          loading={loading}
          label={translate("mgmt.overview.lowStockLabel")}
          value={state.lowStock ?? "—"}
          hint={translate("mgmt.overview.lowStockHint")}
          onClick={() => onNavigate(routes.adminInventory)}
        />
        <KpiCard
          icon="shield"
          tone={pending ? "danger" : "neutral"}
          loading={loading}
          label={translate("mgmt.overview.pendingLabel")}
          value={pending}
          hint={translate(isAdmin ? "mgmt.overview.pendingHint" : "mgmt.overview.pendingShopsHint")}
          onClick={() => onNavigate(isAdmin ? routes.adminRefunds : routes.adminShops)}
        />
      </div>
      <div className="mgmt-overview__panels">
        <Card className="mgmt-overview__chart">
          {loading ? (
            <p className="muted" role="status">{translate("common.loading")}</p>
          ) : chart ? (
            <BarChart title={chart.title} data={chart.data} format={(value) => money(value, currency)} />
          ) : (
            <EmptyState hint={translate("mgmt.overview.noSales")} icon="receipt" />
          )}
        </Card>
        <Card className="mgmt-overview__attention">
          <h2>{translate("mgmt.overview.attention")}</h2>
          {attention.length ? (
            <ul className="attention-list">
              {attention.map(([route, key, value]) => (
                <li key={key}>
                  <button type="button" className="attention-list__item" onClick={() => onNavigate(route)}>
                    {translate(key, { count: value })}
                  </button>
                </li>
              ))}
            </ul>
          ) : (
            <p className="muted">{loading ? translate("common.loading") : translate("mgmt.overview.attentionNone")}</p>
          )}
        </Card>
      </div>
    </div>
  );
}
