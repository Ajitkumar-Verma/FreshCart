import { useCallback, useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { emailStates } from "../constants/commerce";
import { dateTime } from "../utils/format";

export function OrderEmailsPanel() {
  const [items, setItems] = useState([]);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const load = useCallback(async () => {
    setLoading(true); setError("");
    try { const result = await allApi.orderEmails.list(); setItems(result.data || []); }
    catch (exception) { setError(exception.message); }
    finally { setLoading(false); }
  }, []);
  useEffect(() => { load(); }, [load]);
  return <div className="management-panel"><div className="panel-heading"><div><h2>Order email delivery</h2><p className="muted">The latest 200 messages. Pending messages send when mail delivery is available.</p></div><Button variant="secondary" disabled={loading} onClick={load}>{loading ? "Refreshing…" : "Refresh"}</Button></div>
    {error && <p className="field__error" role="alert">{error}</p>}
    {!items.length && <p className="muted">{loading ? "Loading email history…" : "No order emails yet."}</p>}
    {items.map((item) => <article className="email-delivery-row" key={item.id}><div><strong>{item.title}</strong><small>{item.recipient} · {dateTime(item.createdOn)}</small><details><summary>Message details</summary><p className="preserve-lines">{item.message}</p><small>Order {item.orderId}</small></details></div><div><span className="status-pill">{emailStates[item.status] || "Unknown"}</span><small>{item.attempts} attempt{item.attempts === 1 ? "" : "s"}{item.sentAt ? ` · Sent ${dateTime(item.sentAt)}` : ""}</small></div></article>)}
  </div>;
}
