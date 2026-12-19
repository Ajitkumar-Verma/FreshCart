import { useId } from "react";
import { translate } from "../../translations";
import { dateTime } from "../../utils/format";
import { Button } from "../Button";
import { Icon } from "../Icon";
import { StatusChip } from "../StatusChip";

/** One notification on the timeline; unread ones are highlighted and mark themselves read when activated. */
export function NotificationCard({ item, disabled, updating, onRead, onOpen, onDelete }) {
  const id = useId(),
    unread = !item.readAt;
  const activate = () => {
    if (unread && !disabled) onRead(item);
  };
  return (
    <li className={"acct-note" + (unread ? " is-unread" : "")}>
      <span className="acct-note__dot" aria-hidden="true">
        <Icon name={item.productId ? "tag" : "package"} size={16} />
      </span>
      <article
        className="card acct-note__card"
        aria-labelledby={id}
        aria-describedby={unread ? id + "-hint" : undefined}
        aria-busy={updating}
        tabIndex={unread ? 0 : undefined}
        onClick={(event) => {
          if (!event.target.closest("button,a,input,select,textarea")) activate();
        }}
        onKeyDown={(event) => {
          if (event.target === event.currentTarget && (event.key === "Enter" || event.key === " ")) {
            event.preventDefault();
            activate();
          }
        }}
      >
        <header>
          <strong id={id}>{item.title}</strong>
          {unread && <StatusChip tone="info">{translate("acct.notes.unread")}</StatusChip>}
        </header>
        {unread && <span id={id + "-hint"} className="sr-only">{translate("acct.notes.hint")}</span>}
        <time dateTime={item.createdOn}>{dateTime(item.createdOn)}</time>
        <p className="acct-note__message">{item.message}</p>
        <div className="workflow-actions">
          <Button variant="secondary" size="small" disabled={disabled} onClick={() => onOpen(item)}>
            {translate(item.productId ? "acct.notes.viewProduct" : "acct.notes.viewOrders")}
          </Button>
          <Button variant="ghost" size="small" className="danger-text" disabled={disabled} loading={updating} onClick={() => onDelete(item)}>
            {translate("acct.delete")}
          </Button>
        </div>
      </article>
    </li>
  );
}
