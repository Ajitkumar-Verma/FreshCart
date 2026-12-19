import { translate } from "../../translations";
import { dateTime } from "../../utils/format";
import { orderStatusLabel, orderTone } from "./orderStatus";

/** Vertical timeline of status changes, newest last as recorded. */
export function OrderTimeline({ entries = [] }) {
  if (!entries.length) return null;
  return (
    <section className="card ord-timeline">
      <h2>{translate("acct.ord.updates")}</h2>
      <ol>
        {entries.map((entry) => (
          <li key={entry.id} className={"ord-timeline__item ord-timeline__item--" + (orderTone[entry.status] || "info")}>
            <strong>{orderStatusLabel(entry.status)}</strong>
            <time dateTime={entry.createdOn}>{dateTime(entry.createdOn)}</time>
            {entry.changedByDisplayName && <small className="muted">{translate("acct.ord.updatedBy", { name: entry.changedByDisplayName })}</small>}
            {entry.customerNote && <p>{entry.customerNote}</p>}
          </li>
        ))}
      </ol>
    </section>
  );
}
