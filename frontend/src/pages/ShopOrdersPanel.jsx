import { ShipmentTrackingEditor } from "../features/ShipmentTracking";
import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { FormField, Select, TextArea } from "../components/ui/FormField";
import { orderStates } from "../constants/commerce";
import { dateOnly, money } from "../utils/format";

const nextStates = { 0: [1, 6], 1: [2, 6], 2: [3], 3: [4], 4: [5], 5: [], 6: [] };
export function ShopOrdersPanel({ shops, isAdmin, onOpenCustomer }) {
  const [shopId, setShopId] = useState("");
  const [orders, setOrders] = useState([]);
  const [branches, setBranches] = useState([]);
  const [details, setDetails] = useState({});
  const [choices, setChoices] = useState({});
  const [notes, setNotes] = useState({});
  const [busy, setBusy] = useState("");
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const load = async () => setOrders((await allApi.shopOrders.list(shopId)).data || []);
  useEffect(() => { setShopId((current) => shops.some((shop) => shop.id === current) ? current : shops[0]?.id || ""); }, [shops]);
  useEffect(() => {
    let active = true;
    setOrders([]); setDetails({}); setChoices({}); setNotes({}); setBranches([]); setError("");
    if (shopId) Promise.all([allApi.shopOrders.list(shopId), allApi.branches.list(shopId)]).then(([list, locations]) => { if (active) { setOrders(list.data || []); setBranches(locations.data || []); } }).catch((exception) => { if (active) setError(exception.message); });
    return () => { active = false; };
  }, [shopId]);
  const open = async (order) => {
    if (details[order.id]) { setDetails((current) => ({ ...current, [order.id]: null })); return; }
    setBusy(order.id); setError("");
    try { const result = await allApi.orders.get(order.orderId); const line = result.data.shopOrders?.find((item) => item.id === order.id); if (!line) throw new Error("This shop shipment is no longer accessible."); setDetails((current) => ({ ...current, [order.id]: { ...line, currencyCode: result.data.currencyCode } })); }
    catch (exception) { setError(exception.message); }
    finally { setBusy(""); }
  };
  return <div className="management-panel"><div className="panel-heading"><h2>Shop orders</h2><Select disabled={Boolean(busy)} value={shopId} onChange={(event) => setShopId(event.target.value)} options={shops.map((shop) => ({ value: shop.id, label: shop.name }))} /></div>
    {error && <p className="field__error" role="alert">{error}</p>}{message && <p role="status">{message}</p>}
    {orders.map((order) => <article className="shop-order-detail" key={order.id}><div className="panel-heading"><div><strong>{order.orderNumber}</strong><small> · {orderStates[order.status]}</small><p>Delivery {dateOnly(order.deliveryDate)} · {branches.find((branch) => branch.id === order.shopBranchId)?.name || "Dispatch branch"}</p></div><div className="workflow-actions">{isAdmin && <button className="text-button" onClick={() => onOpenCustomer(order.orderId)}>Customer order & payment</button>}<Button variant="secondary" disabled={Boolean(busy)} onClick={() => open(order)}>{details[order.id] ? "Hide items" : "View items"}</Button></div></div>
      {details[order.id] && <><ShipmentTrackingEditor shopId={shopId} shipment={order} initial={details[order.id].tracking} /><div className="table-scroll"><table className="invoice-table"><thead><tr><th>Item</th><th>Quantity</th><th>Unit price</th><th>Line total</th></tr></thead><tbody>{details[order.id].items.map((item) => <tr key={item.id}><td>{item.productName}<small>{item.unitName}</small></td><td>{item.quantity}</td><td>{money(item.unitPrice, details[order.id].currencyCode)}</td><td>{money(item.lineTotal, details[order.id].currencyCode)}</td></tr>)}</tbody></table></div><p>Delivery {money(order.deliveryFee, details[order.id].currencyCode)} · <strong>Shipment total before coupon {money(order.shopOrderTotal, details[order.id].currencyCode)}</strong></p></>}
      {(nextStates[order.status] || []).length > 0 && <form className="form-card" onSubmit={async (event) => { event.preventDefault(); setBusy(order.id); setError(""); setMessage(""); try { await allApi.shopOrders.update(shopId, order.id, { status: Number(choices[order.id]), note: notes[order.id]?.trim() || null }); setDetails((current) => ({ ...current, [order.id]: null })); await load(); setMessage("Order status updated. The customer has been notified."); } catch (exception) { setError(exception.message); } finally { setBusy(""); } }}><FormField label="Next status"><Select required value={choices[order.id] || ""} onChange={(event) => setChoices({ ...choices, [order.id]: event.target.value })} options={(nextStates[order.status] || []).map((status) => ({ value: status, label: orderStates[status] }))} /></FormField><FormField label="Status note (optional)"><TextArea maxLength={500} value={notes[order.id] || ""} onChange={(event) => setNotes({ ...notes, [order.id]: event.target.value })} /></FormField><Button type="submit" disabled={Boolean(busy) || !(nextStates[order.status] || []).includes(Number(choices[order.id]))}>{busy === order.id ? "Updating…" : "Update status"}</Button></form>}
    </article>)}
    {shopId && !orders.length && !error && <p className="muted">No orders for this shop.</p>}
  </div>;
}
