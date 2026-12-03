import { useEffect, useState } from "react";
import { adminApi } from "../apis/adminApi";
import { shopApi } from "../apis/shopApi";
import { Button } from "../components/ui/Button";
import { Card } from "../components/ui/Card";
import { FormField, Select, TextInput } from "../components/ui/FormField";
import { localDate } from "../utils/format";

const amount = (value) => Number(value || 0).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
export function SalesReportsPanel({ shops, isAdmin }) {
  const [shopId, setShopId] = useState("");
  const [from, setFrom] = useState(() => localDate(-30));
  const [to, setTo] = useState(() => localDate());
  const [report, setReport] = useState(null);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  useEffect(() => { if (!isAdmin && !shopId && shops[0]) setShopId(shops[0].id); }, [shops, isAdmin, shopId]);
  const load = async (event) => {
    event.preventDefault(); setError(""); setBusy(true);
    try {
      const start = new Date(`${from}T00:00:00`).toISOString();
      const end = new Date(`${to}T23:59:59.999`).toISOString();
      const [sales, products, inventory] = await Promise.all([
        shopId ? shopApi.salesReport(shopId, start, end) : adminApi.platformSales(start, end),
        shopId ? shopApi.popularProducts(shopId, start, end) : Promise.resolve({ data: [] }),
        shopId ? shopApi.lowStock(shopId) : Promise.resolve({ data: [] }),
      ]);
      setReport({ sales: sales.data, products: products.data || [], inventory: inventory.data || [], from, to, shop: shops.find((shop) => shop.id === shopId)?.name || "All shops" });
    } catch (exception) { setError(exception.message); }
    finally { setBusy(false); }
  };
  return <div className="management-panel"><h2>Sales & stock reports</h2><form className="form-grid" onSubmit={load}><FormField label="Shop"><Select required={!isAdmin} value={shopId} onChange={(event) => setShopId(event.target.value)} placeholder={isAdmin ? "All shops (platform report)" : "Choose shop"} options={shops.map((shop) => ({ value: shop.id, label: shop.name }))} /></FormField><FormField label="From"><TextInput required type="date" max={to} value={from} onChange={(event) => setFrom(event.target.value)} /></FormField><FormField label="To"><TextInput required type="date" min={from} value={to} onChange={(event) => setTo(event.target.value)} /></FormField><Button disabled={busy || (!isAdmin && !shopId)} type="submit">{busy ? "Loading…" : "Run report"}</Button></form>
    {error && <p className="field__error" role="alert">{error}</p>}
    {report && <><h3>{report.shop} · {report.from} to {report.to}</h3><div className="stats-row">{[["Orders", report.sales.orderCount], ["Gross total", amount(report.sales.grossTotal)], ["Items", amount(report.sales.subtotal)], ["Delivery", amount(report.sales.deliveryFees)], ["Discounts", amount(report.sales.discounts)]].map(([label, value]) => <Card key={label}><strong>{value}</strong><span>{label}</span></Card>)}</div><p className="muted">Amounts are shown as recorded, without currency conversion.</p>
      <h3>Popular products</h3>{report.products.map((product, index) => <div className="user-row" key={`${product.productName}-${index}`}><div><strong>{product.productName}</strong><small>{product.quantitySold} {product.unitName} · {product.orderCount} orders</small></div><strong>{amount(product.salesTotal)}</strong></div>)}{!report.products.length && <p className="muted">Choose a shop to see its popular products.</p>}
      <h3>Current low stock</h3>{report.inventory.map((item) => <div className="user-row" key={item.id}><strong>{item.productName || item.sku || "Inventory item"}</strong><span>{item.quantityOnHand} remaining</span></div>)}{!report.inventory.length && <p className="muted">No low-stock items reported for the selected shop.</p>}
    </>}
  </div>;
}
