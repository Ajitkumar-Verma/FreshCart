import { useId } from "react";
import { Button } from "../ui/Button";
import { dateTime } from "../../utils/format";

export function NotificationCard({
  item,
  disabled,
  updating,
  onRead,
  onOpen,
  onDelete,
}) {
  const id = useId(),
    unread = !item.readAt;
  const activate = () => {
    if (unread && !disabled) onRead(item);
  };
  return (
    <article
      className={
        "card notification-card" + (unread ? " notification-card--unread" : "")
      }
      aria-labelledby={id}
      aria-describedby={unread ? id + "-hint" : undefined}
      aria-busy={updating}
      tabIndex={unread ? 0 : undefined}
      onClick={(event) => {
        if (!event.target.closest("button,a,input,select,textarea")) activate();
      }}
      onKeyDown={(event) => {
        if (
          event.target === event.currentTarget &&
          (event.key === "Enter" || event.key === " ")
        ) {
          event.preventDefault();
          activate();
        }
      }}
    >
      <div className="panel-heading">
        <strong id={id}>{item.title}</strong>
        {unread && <span className="status-pill">Unread</span>}
      </div>
      {unread && (
        <span id={id + "-hint"} className="sr-only">
          Click this notification or press Enter to mark it as read.
        </span>
      )}
      <time dateTime={item.createdOn}>{dateTime(item.createdOn)}</time>
      <p className="preserve-lines">{item.message}</p>
      <div className="workflow-actions">
        <Button
          variant="secondary"
          disabled={disabled}
          onClick={() => onOpen(item)}
        >
          {item.productId ? "View product" : "View orders"}
        </Button>
        <button
          type="button"
          className="text-button danger-text"
          disabled={disabled}
          onClick={() => onDelete(item)}
        >
          {updating ? "Updating…" : "Delete"}
        </button>
      </div>
    </article>
  );
}
