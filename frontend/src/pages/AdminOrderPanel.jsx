import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { OrderDocumentView } from "../features/OrderDocumentView";
import { Button } from "../components/ui/Button";
import { FormField, TextInput } from "../components/ui/FormField";
import { orderStates } from "../constants/commerce";

export function AdminOrderPanel({ initialOrderId = "" }) {
  const [orderId, setOrderId] = useState(initialOrderId);
  const [order, setOrder] = useState(null);
  const [receipt, setReceipt] = useState("");
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);
  const load = async (id) => {
    setBusy(true); setError(""); setOrder(null); setMessage("");
    try { setOrder((await allApi.orders.get(id.trim())).data); }
    catch (exception) { setError(exception.message); }
    finally { setBusy(false); }
  };
  useEffect(() => { if (initialOrderId) { setOrderId(initialOrderId); load(initialOrderId); } }, [initialOrderId]);
  const payment = order?.document?.payment;
  return <div className="management-panel"><h2>Customer orders & payments</h2><p className="muted">Open an order from Shop orders, or enter its order ID to view the purchase document and payment details.</p><form className="form-grid" onSubmit={(event) => { event.preventDefault(); load(orderId); }}><FormField label="Order ID"><TextInput required disabled={busy} value={orderId} onChange={(event) => setOrderId(event.target.value)} /></FormField><Button type="submit" disabled={busy || !orderId.trim()}>{busy ? "Loading…" : "Open order"}</Button></form>
    {error && <p className="field__error" role="alert">{error}</p>}{message && <p role="status">{message}</p>}
    {order && <><p className="status-pill">{orderStates[order.orderStatus] || "Unknown"}</p>{order.document && <OrderDocumentView document={order.document} />}
      {order.orderStatus === 5 && payment?.method === 0 && payment.status === 0 && <form className="form-card security-card" onSubmit={async (event) => { event.preventDefault(); setBusy(true); setError(""); setMessage(""); try { await allApi.orders.confirmCash(order.id, { receiptReference: receipt.trim() }); setOrder((await allApi.orders.get(order.id)).data); setReceipt(""); setMessage("Cash receipt recorded. The customer has been notified."); } catch (exception) { setError(exception.message); } finally { setBusy(false); } }}><h3>Record cash received</h3><FormField label="Receipt reference"><TextInput required maxLength={200} value={receipt} onChange={(event) => setReceipt(event.target.value)} /></FormField><Button disabled={busy || !receipt.trim()} type="submit">Confirm cash received</Button></form>}
    </>}
  </div>;
}
