import { useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { routes } from "../constants/routes";
import { dateTime } from "../utils/format";

export function NotificationsPage({ notifications, onNavigate }) {
  const [error, setError] = useState("");
  const [busy, setBusy] = useState("");
  const act = async (item, remove) => {
    setBusy(item.id); setError("");
    try { await (remove ? allApi.notifications.remove(item.id) : allApi.notifications.read(item.id)); await notifications.refresh(); }
    catch (exception) { setError(exception.message); }
    finally { setBusy(""); }
  };
  return <section className="section narrow"><p className="eyebrow">YOUR UPDATES</p><h1>Notifications.</h1>
    <div className="panel-heading"><p>{notifications.unread} unread</p><Button variant="secondary" disabled={notifications.loading} onClick={notifications.refresh}>{notifications.loading ? "Refreshing…" : "Refresh"}</Button></div>
    {(error || notifications.error) && <p className="field__error" role="alert">{error || notifications.error}</p>}
    {!notifications.items.length && <p className="empty-state">{notifications.loading ? "Loading updates…" : "You’re all caught up. Your order and payment updates will appear here."}</p>}
    <div className="notification-list">{notifications.items.map((item) => <article className={`card notification-card ${item.readAt ? "" : "notification-card--unread"}`} key={item.id}>
      <div className="panel-heading"><strong>{item.title}</strong>{!item.readAt && <span className="status-pill">Unread</span>}</div>
      <time dateTime={item.createdOn}>{dateTime(item.createdOn)}</time><p className="preserve-lines">{item.message}</p>
      <div className="workflow-actions"><Button variant="secondary" onClick={() => onNavigate(routes.orders)}>View orders</Button>{!item.readAt && <button className="text-button" disabled={Boolean(busy)} onClick={() => act(item, false)}>Mark as read</button>}<button className="text-button danger-text" disabled={Boolean(busy)} onClick={() => act(item, true)}>{busy === item.id ? "Updating…" : "Delete"}</button></div>
    </article>)}</div>
  </section>;
}
