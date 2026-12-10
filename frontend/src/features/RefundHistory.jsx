import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { dateTime, money } from "../utils/format";

const states = {
  0: "Pending review / settlement",
  1: "Completed",
  2: "Rejected",
};

export function RefundHistory({ orderId, currency, revision = 0 }) {
  const [items, setItems] = useState([]);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const [refresh, setRefresh] = useState(0);
  useEffect(() => {
    let active = true;
    setLoading(true);
    setError("");
    allApi.orders
      .refundHistory(orderId)
      .then(({ data }) => {
        if (active) setItems(data || []);
      })
      .catch((exception) => {
        if (active) setError(exception.message);
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, [orderId, revision, refresh]);
  return (
    <section className="management-panel">
      <div className="panel-heading">
        <h3>Refund progress</h3>
        <Button
          variant="secondary"
          disabled={loading}
          onClick={() => setRefresh((value) => value + 1)}
        >
          Refresh refunds
        </Button>
      </div>
      {loading && <p role="status">Loading refund history…</p>}
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {items.map((item) => (
        <article className="user-row" key={item.id}>
          <div>
            <strong>
              {money(item.amount, currency)} ·{" "}
              {states[item.status] || "Unknown"}
            </strong>
            <p>{item.reason}</p>
            <small>Requested {dateTime(item.createdOn)}</small>
            {item.status === 1 && item.gatewayReference && (
              <small>Receipt: {item.gatewayReference}</small>
            )}
          </div>
        </article>
      ))}
      {!loading && !items.length && !error && (
        <p className="muted">No refund requests for this order.</p>
      )}
      <small>
        Refunds are shown separately from your original purchase total.
      </small>
    </section>
  );
}
