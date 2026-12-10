import { FilterDialog } from "../components/ui/FilterDialog";
import { operationsApi } from "../apis/operationsApi";
import { OperationsReport } from "../components/operations/OperationsReport";
import { downloadBlob } from "../utils/format";
import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { adminApi } from "../apis/adminApi";
import { shopApi } from "../apis/shopApi";
import { Button } from "../components/ui/Button";
import { Card } from "../components/ui/Card";
import { FormField, Select, TextInput } from "../components/ui/FormField";
import { localDate } from "../utils/format";

const amount = (value) =>
  Number(value || 0).toLocaleString(undefined, {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  });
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
  const load = async (event) => {
    event.preventDefault();
    setError("");
    setBusy(true);
    try {
      const start = `${from}T00:00:00Z`;
      const end = `${to}T23:59:59.999Z`;
      const [sales, products, inventory, branches] = await Promise.all([
        shopId
          ? shopApi.salesReport(shopId, start, end)
          : adminApi.platformSales(start, end),
        shopId
          ? shopApi.popularProducts(shopId, start, end)
          : Promise.resolve({ data: [] }),
        shopId ? shopApi.lowStock(shopId) : Promise.resolve({ data: [] }),
        shopId ? allApi.branches.list(shopId) : Promise.resolve({ data: [] }),
      ]);
      setReport({
        shopId,
        sales: sales.data,
        products: products.data || [],
        inventory: inventory.data || [],
        branches: branches.data || [],
        from,
        to,
        shop: shops.find((shop) => shop.id === shopId)?.name || "All shops",
      });
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  const exportSummary = async (kind) => {
    setExporting(true);
    setError("");
    try {
      downloadBlob(
        await operationsApi.export(
          report.shopId,
          report.from,
          report.to,
          "exports/" + kind,
        ),
        `freshcart-${kind}-${report.from}-${report.to}.csv`,
      );
    } catch (exception) {
      setError(exception.message);
    } finally {
      setExporting(false);
    }
  };
  return (
    <div className="management-panel">
      <h2>Sales & stock reports</h2>
      <FilterDialog active={Boolean(report)}>
        <form className="form-grid" onSubmit={load}>
          <FormField label="Shop">
            <Select
              required={!isAdmin}
              value={shopId}
              onChange={(event) => setShopId(event.target.value)}
              placeholder={
                isAdmin ? "All shops (platform report)" : "Choose shop"
              }
              options={shops.map((shop) => ({
                value: shop.id,
                label: shop.name,
              }))}
            />
          </FormField>
          <FormField label="From (UTC date)">
            <TextInput
              required
              type="date"
              max={to}
              value={from}
              onChange={(event) => setFrom(event.target.value)}
            />
          </FormField>
          <FormField label="To (UTC date)">
            <TextInput
              required
              type="date"
              min={from}
              value={to}
              onChange={(event) => setTo(event.target.value)}
            />
          </FormField>
          <Button disabled={busy || (!isAdmin && !shopId)} type="submit">
            {busy ? "Loading…" : "Run report"}
          </Button>
          <Button
            type="button"
            variant="secondary"
            disabled={busy}
            onClick={() => {
              setShopId(isAdmin ? "" : shops[0]?.id || "");
              setFrom(localDate(-30));
              setTo(localDate());
              setReport(null);
            }}
          >
            Reset filters
          </Button>
        </form>
      </FilterDialog>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {report && (
        <>
          <h3>
            {report.shop} · {report.from} to {report.to}
          </h3>
          <div className="stats-row">
            {[
              ["Orders", report.sales.orderCount],
              ["Gross total", amount(report.sales.grossTotal)],
              ["Items", amount(report.sales.subtotal)],
              ["Delivery", amount(report.sales.deliveryFees)],
              ["Discounts", amount(report.sales.discounts)],
            ].map(([label, value]) => (
              <Card key={label}>
                <strong>{value}</strong>
                <span>{label}</span>
              </Card>
            ))}
          </div>
          <p className="muted">
            Amounts are shown as recorded, without currency conversion.
          </p>
          <div className="workflow-actions">
            <Button
              variant="secondary"
              disabled={exporting}
              onClick={() => exportSummary("sales")}
            >
              Export sales CSV
            </Button>
            <Button
              variant="secondary"
              disabled={exporting || !report.shopId}
              onClick={() => exportSummary("products")}
            >
              Export products CSV
            </Button>
            <Button
              variant="secondary"
              disabled={exporting || !report.shopId}
              onClick={() => exportSummary("stock")}
            >
              Export stock CSV
            </Button>
          </div>
          <p className="muted">
            Exports are freshly generated by the API, permission checked and
            audited. Product exports include up to 100 ranked products. Stock
            exports are current snapshots.
          </p>
          <p className="muted">
            Sales currency:{" "}
            {report.sales.currencyCode ||
              (report.sales.orderCount
                ? "Mixed / unspecified; totals have no currency conversion"
                : "No sales in this range")}
          </p>
          <h3>Popular products</h3>
          {report.products.map((product, index) => (
            <div className="user-row" key={`${product.productName}-${index}`}>
              <div>
                <strong>{product.productName}</strong>
                <small>
                  {product.quantitySold} {product.unitName} ·{" "}
                  {product.orderCount} orders
                </small>
              </div>
              <strong>
                {amount(product.salesTotal)} {product.currencyCode || ""}
              </strong>
            </div>
          ))}
          {!report.products.length && (
            <p className="muted">Choose a shop to see its popular products.</p>
          )}
          <h3>Current low stock</h3>
          {report.inventory.map((item) => (
            <div className="user-row" key={item.id}>
              <strong>
                {item.productName || item.sku || "Inventory item"}
              </strong>
              <span>
                {report.branches.find(
                  (branch) => branch.id === item.shopBranchId,
                )?.name || "Dispatch branch"}{" "}
                · {item.quantityOnHand} remaining · threshold{" "}
                {item.reorderLevel}
              </span>
            </div>
          ))}
          {!report.inventory.length && (
            <p className="muted">
              No low-stock items reported for the selected shop.
            </p>
          )}
          <OperationsReport
            shopId={report.shopId}
            from={report.from}
            to={report.to}
          />
        </>
      )}
    </div>
  );
}
