import { useEffect, useState } from "react";
import { adminApi } from "../../api/adminApi";
import { allApi } from "../../api/allApi";
import { operationsApi } from "../../api/operationsApi";
import { shopApi } from "../../api/shopApi";
import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { DataTable } from "../../components/DataTable";
import { FilterPanel } from "../../components/FilterPanel";
import { DatePicker, FormField } from "../../components/FormField";
import { OperationsReport } from "../../components/operations/OperationsReport";
import { KpiCard } from "../../components/operations/KpiCard";
import { ScopeSelect } from "../../components/operations/ScopeSelect";
import { ValidatedForm } from "../../components/ValidatedForm";
import { useListQuery } from "../../hooks/useListQuery";
import { formatLocale, translate } from "../../translations";
import { saveFile } from "../../utils/fileContent";
import { localDate } from "../../utils/format";

const amount = (value) => Number(value || 0).toLocaleString(formatLocale(), { minimumFractionDigits: 2, maximumFractionDigits: 2 });

/** Stock rows at or below their reorder level for one shop: paged, searched and sorted by the API. */
function LowStockTable({ shopId, branchName }) {
  const list = useListQuery(shopId ? `/api/shops/${shopId}/inventory/low-stock/page` : null);
  return (
    <DataTable
      title={translate("mgmt.reports.lowStock")}
      items={list.items}
      server={list.server}
      emptyHint={translate("mgmt.reports.lowStockNone")}
      columns={[
        { key: "name", sortKey: "name", label: translate("mgmt.inventory.product"), value: (i) => i.productName || i.sku },
        { key: "branch", sortKey: "branch", label: translate("mgmt.scope.branch"), value: branchName },
        { key: "left", sortKey: "onHand", label: translate("mgmt.inventory.onHand"), value: (i) => i.quantityOnHand },
        { key: "threshold", sortKey: "reorderLevel", label: translate("mgmt.inventory.reorder"), value: (i) => i.reorderLevel },
      ]}
    />
  );
}

export function SalesReportsPanel({ shops, isAdmin }) {
  const [shopId, setShopId] = useState("");
  const [from, setFrom] = useState(() => localDate(-30));
  const [to, setTo] = useState(() => localDate());
  const [exporting, setExporting] = useState(false);
  const [report, setReport] = useState(null);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  useEffect(() => {
    if (!isAdmin && !shopId && shops[0]) setShopId(shops[0].id);
  }, [shops, isAdmin, shopId]);
  const load = async () => {
    setError("");
    setBusy(true);
    try {
      const start = `${from}T00:00:00Z`;
      const end = `${to}T23:59:59.999Z`;
      const [sales, products, branches] = await Promise.all([
        shopId ? shopApi.salesReport(shopId, start, end) : adminApi.platformSales(start, end),
        shopId ? shopApi.popularProducts(shopId, start, end) : Promise.resolve({ data: [] }),
        shopId ? allApi.branches.list(shopId) : Promise.resolve({ data: [] }),
      ]);
      setReport({
        shopId,
        sales: sales.data,
        products: products.data || [],
        stamp: Date.now(),
        branches: branches.data || [],
        from,
        to,
        shop: shops.find((shop) => shop.id === shopId)?.name || translate("mgmt.scope.allShops"),
      });
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  useEffect(() => {
    if (isAdmin || shopId) load();
  }, [shopId]);
  const exportSummary = async (kind) => {
    setExporting(true);
    setError("");
    try {
      saveFile((await operationsApi.export(report.shopId, report.from, report.to, "exports/" + kind)).data);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setExporting(false);
    }
  };
  const branchName = (item) => report.branches.find((branch) => branch.id === item.shopBranchId)?.name || translate("mgmt.inventory.dispatchBranch");
  return (
    <div className="management-panel mgmt-stack">
      <div className="mgmt-toolbar">
        <ScopeSelect shops={shops} value={shopId} onChange={setShopId} allowAll={isAdmin} placeholder={translate(isAdmin ? "mgmt.reports.platform" : "mgmt.scope.chooseShop")} />
        <FilterPanel label={translate("mgmt.reports.period")} count={1}>
          <ValidatedForm
            className="form-grid"
            onSubmit={(event) => {
              event.preventDefault();
              load();
            }}
          >
            <FormField label={translate("mgmt.reports.from")}>
              <DatePicker required clearable={false} name="from" max={to} value={from} onChange={(event) => setFrom(event.target.value)} />
            </FormField>
            <FormField label={translate("mgmt.reports.to")}>
              <DatePicker required clearable={false} name="to" min={from} value={to} onChange={(event) => setTo(event.target.value)} />
            </FormField>
            <div className="modal__actions">
              <Button type="submit" loading={busy} disabled={!isAdmin && !shopId}>
                {translate("mgmt.reports.run")}
              </Button>
            </div>
          </ValidatedForm>
        </FilterPanel>
      </div>
      {error && <Alert type="error">{error}</Alert>}
      {report && (
        <>
          <h2>{translate("mgmt.reports.heading", { shop: report.shop, from: report.from, to: report.to })}</h2>
          <div className="kpi-grid">
            <KpiCard icon="bag" tone="info" label={translate("mgmt.reports.orders")} value={Number(report.sales.orderCount || 0).toLocaleString(formatLocale())} />
            <KpiCard icon="receipt" tone="success" label={translate("mgmt.reports.gross")} value={amount(report.sales.grossTotal)} />
            <KpiCard icon="package" label={translate("mgmt.reports.itemsTotal")} value={amount(report.sales.subtotal)} />
            <KpiCard icon="truck" label={translate("mgmt.reports.delivery")} value={amount(report.sales.deliveryFees)} />
            <KpiCard icon="gift" label={translate("mgmt.reports.discounts")} value={amount(report.sales.discounts)} />
          </div>
          <p className="muted">{translate("mgmt.reports.noConversion")}</p>
          <p className="muted">
            {translate("mgmt.reports.currency", {
              value:
                report.sales.currencyCode ||
                translate(report.sales.orderCount ? "mgmt.reports.mixed" : "mgmt.reports.noSales"),
            })}
          </p>
          <div className="mgmt-toolbar">
            <Button variant="secondary" icon="download" disabled={exporting} onClick={() => exportSummary("sales")}>
              {translate("mgmt.reports.exportSales")}
            </Button>
            <Button variant="secondary" icon="download" disabled={exporting || !report.shopId} onClick={() => exportSummary("products")}>
              {translate("mgmt.reports.exportProducts")}
            </Button>
            <Button variant="secondary" icon="download" disabled={exporting || !report.shopId} onClick={() => exportSummary("stock")}>
              {translate("mgmt.reports.exportStock")}
            </Button>
          </div>
          <p className="muted">{translate("mgmt.reports.exportNote")}</p>
          <DataTable
            title={translate("mgmt.reports.popular")}
            items={report.products}
            getKey={(product) => product.productName + product.unitName}
            emptyHint={translate("mgmt.reports.popularNone")}
            columns={[
              { key: "name", label: translate("mgmt.inventory.product"), value: (p) => p.productName },
              { key: "sold", label: translate("mgmt.reports.sold"), value: (p) => `${p.quantitySold} ${p.unitName}` },
              { key: "orders", label: translate("mgmt.reports.orders"), value: (p) => p.orderCount },
              { key: "total", label: translate("mgmt.reports.salesTotal"), value: (p) => `${amount(p.salesTotal)} ${p.currencyCode || ""}`.trim() },
            ]}
          />
          <LowStockTable key={`${report.shopId}-${report.stamp}`} shopId={report.shopId} branchName={branchName} />
          <OperationsReport shopId={report.shopId} from={report.from} to={report.to} />
        </>
      )}
    </div>
  );
}
