import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { translate } from "../../translations";
import { dateTime, money } from "../../utils/format";
import { Alert } from "../Alert";
import { Button } from "../Button";
import { EmptyState } from "../EmptyState";
import { Skeleton } from "../Skeleton";
import { StatusChip } from "../StatusChip";

const tones = { 0: "warning", 1: "success", 2: "danger" };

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
      .then(({ data }) => active && setItems(data || []))
      .catch((exception) => active && setError(exception.message))
      .finally(() => active && setLoading(false));
    return () => {
      active = false;
    };
  }, [orderId, revision, refresh]);
  return (
    <section className="stack">
      <div className="row ord-modal-head">
        <p className="muted">{translate("acct.refund.note")}</p>
        <Button variant="secondary" size="small" icon="refresh" loading={loading} onClick={() => setRefresh((value) => value + 1)}>
          {translate("acct.refund.refresh")}
        </Button>
      </div>
      {loading && !items.length && <Skeleton height={64} />}
      {error && <Alert type="error">{error}</Alert>}
      {items.map((item) => (
        <article className="card ord-refund" key={item.id}>
          <header>
            <strong>{money(item.amount, currency)}</strong>
            <StatusChip tone={tones[item.status] || "neutral"}>{translate("acct.refund.status." + item.status)}</StatusChip>
          </header>
          <p>{item.reason}</p>
          <small className="muted">{translate("acct.refund.requested", { date: dateTime(item.createdOn) })}</small>
          {item.status === 1 && item.gatewayReference && (
            <small className="muted">{translate("acct.refund.receipt", { value: item.gatewayReference })}</small>
          )}
        </article>
      ))}
      {!loading && !items.length && !error && <EmptyState icon="receipt" hint={translate("acct.refund.none")} />}
    </section>
  );
}
