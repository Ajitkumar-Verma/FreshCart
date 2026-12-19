import { useState } from "react";
import { Button } from "../../components/Button";
import { CardListControls, CardListFooter } from "../../components/CardListControls";
import { EmptyState } from "../../components/EmptyState";
import { StatusChip } from "../../components/StatusChip";
import { StatusFilter } from "../../components/operations/StatusFilter";
import { orderStatusLabel, orderTone, paymentStatusLabel, paymentTone } from "../../components/orders/orderStatus";
import { orderStates } from "../../config/commerce";
import { routes } from "../../config/routes";
import { useListQuery } from "../../hooks/useListQuery";
import { translate } from "../../translations";
import { dateTime, money } from "../../utils/format";

/** Server-searched, server-filtered, server-sorted and server-paged list of customer orders (administrators only). */
export function AdminOrderPanel({ onNavigate }) {
  const [status, setStatus] = useState("");
  const list = useListQuery("/api/orders/search/page", { filters: { status }, errorPage: false });
  const searched = Boolean(list.query.trim()) || status !== "";
  return (
    <div className="management-panel">
      <div className="data-grid">
        <div className="data-grid__toolbar">
          <div className="data-grid__title">
            <h3>{translate("mgmt.orders.find")}</h3>
          </div>
        </div>
        <small className="field__hint" id="mgmt-orders-find-hint">
          {translate("mgmt.orders.findHint")}
        </small>
      </div>
      <CardListControls
        list={list}
        title={translate("nav.orders")}
        sorts={[
          { value: "createdOn", label: translate("mgmt.queue.created") },
          { value: "number", label: translate("mgmt.shopOrders.order") },
          { value: "customer", label: translate("mgmt.role.customer") },
          { value: "status", label: translate("acct.ord.status") },
          { value: "payment", label: translate("acct.ord.payment") },
          { value: "total", label: translate("acct.ord.total") },
        ]}
      >
        <StatusFilter
          value={status}
          onChange={setStatus}
          options={orderStates.map((value) => ({ value: String(value), label: orderStatusLabel(value) }))}
        />
        <Button variant="secondary" icon="refresh" onClick={list.reload} disabled={list.loading}>
          {translate("mgmt.common.refresh")}
        </Button>
      </CardListControls>
      {list.loading && !list.items.length && <p role="status">{translate("mgmt.orders.searching")}</p>}
      {list.error && (
        <p className="field__error" role="alert">
          {list.error.message}
        </p>
      )}
      {!list.loading && !list.error && !list.items.length && (
        <EmptyState
          title={searched ? translate("table.noMatches") : undefined}
          hint={translate(searched ? "mgmt.orders.noMatch" : "mgmt.orders.none")}
          icon={searched ? "search" : "inbox"}
        />
      )}
      <div className="lookup-results" aria-label={translate("mgmt.orders.results")}>
        {list.items.map((result) => (
          <article className="lookup-order" key={result.id}>
            <div>
              <strong>{result.orderNumber}</strong>
              <span>{result.customerName || translate("mgmt.role.customer")}</span>
              <small>{result.customerEmail}</small>
              <small>
                {result.productName || translate("mgmt.orders.items")}
                {result.itemCount > 1 && " " + translate("mgmt.orders.more", { count: result.itemCount - 1 })}
              </small>
              <small>{dateTime(result.createdOn)}</small>
            </div>
            <div>
              <strong>{money(result.grandTotal, result.currencyCode)}</strong>
              {result.includedGstAmount != null && (
                <small>{translate("mgmt.orders.gst", { amount: money(result.includedGstAmount, result.currencyCode) })}</small>
              )}
              <span className="lookup-order__chips">
                <StatusChip tone={orderTone[result.orderStatus] || "neutral"}>
                  {orderStatusLabel(result.orderStatus)}
                </StatusChip>
                <StatusChip tone={paymentTone[result.paymentStatus] || "neutral"}>
                  {paymentStatusLabel(result.paymentStatus)}
                </StatusChip>
              </span>
              <Button variant="secondary" onClick={() => onNavigate(routes.managedOrderPrefix + result.id)}>
                {translate("mgmt.orders.open")}
              </Button>
            </div>
          </article>
        ))}
      </div>
      <CardListFooter list={list} />
    </div>
  );
}
