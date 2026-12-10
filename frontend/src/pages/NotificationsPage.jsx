import { useRef, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { NotificationCard } from "../components/notifications/NotificationCard";
import { routes } from "../constants/routes";

export function NotificationsPage({ notifications, onNavigate }) {
  const [error, setError] = useState(""),
    [busy, setBusy] = useState("");
  const pending = useRef(false);
  const act = async (item, remove = false) => {
    if (!remove && item.readAt) return true;
    if (pending.current) return false;
    pending.current = true;
    setBusy(item.id);
    setError("");
    try {
      if (remove) {
        await allApi.notifications.remove(item.id);
        await notifications.refresh();
      } else await notifications.markRead(item.id);
      return true;
    } catch (exception) {
      setError(exception.message);
      return false;
    } finally {
      pending.current = false;
      setBusy("");
    }
  };
  return (
    <section className="section narrow">
      <p className="eyebrow">YOUR UPDATES</p>
      <h1>Notifications.</h1>
      <div className="panel-heading">
        <p>{notifications.unread} unread</p>
        <Button
          variant="secondary"
          disabled={notifications.loading || Boolean(busy)}
          onClick={notifications.refresh}
        >
          {notifications.loading ? "Refreshing…" : "Refresh"}
        </Button>
      </div>
      {(error || notifications.error) && (
        <p className="field__error" role="alert">
          {error || notifications.error}
        </p>
      )}
      {!notifications.items.length && (
        <p className="empty-state">
          {notifications.loading
            ? "Loading updates…"
            : "You’re all caught up. Your order and payment updates will appear here."}
        </p>
      )}
      <div className="notification-list">
        {notifications.items.map((item) => (
          <NotificationCard
            key={item.id}
            item={item}
            disabled={Boolean(busy)}
            updating={busy === item.id}
            onRead={(entry) => act(entry)}
            onOpen={async (entry) => {
              if (await act(entry))
                onNavigate(
                  entry.productId
                    ? routes.productPagePrefix + entry.productId
                    : routes.orders,
                );
            }}
            onDelete={(entry) => act(entry, true)}
          />
        ))}
      </div>
    </section>
  );
}
