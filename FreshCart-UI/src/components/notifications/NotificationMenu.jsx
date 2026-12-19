import { useEffect, useRef, useState } from "react";
import { routes } from "../../config/routes";
import { toast } from "../../utils/toast";
import { dateTime } from "../../utils/format";
import { translate } from "../../translations";
import { Icon } from "../Icon";

export function NotificationMenu({ route, isAuthenticated, notifications, unreadCount, onNavigate, onOpen }) {
  const ref = useRef(null);
  const [open, setOpen] = useState(false);
  const [busy, setBusy] = useState(false);

  useEffect(() => setOpen(false), [route, isAuthenticated]);
  useEffect(() => {
    if (!open) return undefined;
    const outside = (event) => {
      if (!ref.current?.contains(event.target)) setOpen(false);
    };
    const escape = (event) => {
      if (event.key === "Escape") setOpen(false);
    };
    document.addEventListener("pointerdown", outside);
    document.addEventListener("keydown", escape);
    return () => {
      document.removeEventListener("pointerdown", outside);
      document.removeEventListener("keydown", escape);
    };
  }, [open]);

  const openNotification = async (item) => {
    try {
      if (!item.readAt) await notifications.markRead(item.id);
      setOpen(false);
      onNavigate(item.productId ? routes.productPagePrefix + item.productId : routes.orders);
    } catch (exception) {
      toast.error(exception.message);
    }
  };
  const markAll = async () => {
    const unread = (notifications?.items || []).filter((item) => !item.readAt);
    if (!unread.length) return;
    setBusy(true);
    try {
      await Promise.all(unread.map((item) => notifications.markRead(item.id)));
    } catch (exception) {
      toast.error(exception.message);
    } finally {
      setBusy(false);
    }
  };

  return (
    <div className="header-notifications" ref={ref}>
      <button
        className="icon-button header-icon"
        type="button"
        aria-expanded={open}
        aria-controls="header-notification-panel"
        aria-label={translate("nav.notifications") + ", " + translate("nav.unread", { count: unreadCount })}
        onClick={() => {
          if (!isAuthenticated) {
            onNavigate(routes.notifications);
            return;
          }
          setOpen((value) => !value);
          onOpen?.();
        }}
      >
        <Icon name="bell" size={22} />
        {unreadCount > 0 && <span className="count-badge">{unreadCount > 99 ? "99+" : unreadCount}</span>}
      </button>
      {open && (
        <section className="header-notification-panel" id="header-notification-panel" aria-label={translate("nav.notifications")}>
          <div className="header-notification-panel__heading">
            <div>
              <h2>{translate("nav.notifications")}</h2>
              <span>{translate("nav.unread", { count: unreadCount })}</span>
            </div>
            <button type="button" className="text-button" onClick={markAll} disabled={!unreadCount || busy}>
              {busy ? translate("nav.updating") : translate("nav.markRead")}
            </button>
          </div>
          {!notifications?.items?.length && (
            <p className="header-notification-panel__empty">
              <Icon name="check" size={20} /> {translate("nav.caughtUp")}
            </p>
          )}
          <div className="header-notification-panel__list">
            {(notifications?.items || []).slice(0, 6).map((item) => (
              <button
                type="button"
                key={item.id}
                className={"header-notification-item" + (!item.readAt ? " header-notification-item--unread" : "")}
                onClick={() => openNotification(item)}
              >
                <span className="header-notification-item__title">{item.title}</span>
                <span className="header-notification-item__message">{item.message}</span>
                <time dateTime={item.createdOn}>{dateTime(item.createdOn)}</time>
              </button>
            ))}
          </div>
          <button
            type="button"
            className="header-notification-panel__all"
            onClick={() => {
              setOpen(false);
              onNavigate(routes.notifications);
            }}
          >
            {translate("nav.viewNotifications")}
          </button>
        </section>
      )}
    </div>
  );
}
