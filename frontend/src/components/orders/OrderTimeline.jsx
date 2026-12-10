import { orderStates } from "../../constants/commerce";
import { dateTime } from "../../utils/format";

export function OrderTimeline({ entries = [] }) {
  if (!entries.length) return null;
  return (
    <section className="management-panel order-timeline">
      <h2>Order updates</h2>
      <ol>
        {entries.map((entry) => (
          <li key={entry.id}>
            <div>
              <strong>{orderStates[entry.status] || "Order updated"}</strong>
              <time>{dateTime(entry.createdOn)}</time>
              {entry.changedByDisplayName && (
                <small>Updated by {entry.changedByDisplayName}</small>
              )}
              {entry.customerNote && <p>{entry.customerNote}</p>}
            </div>
          </li>
        ))}
      </ol>
    </section>
  );
}
