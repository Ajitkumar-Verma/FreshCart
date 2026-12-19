import { useState } from "react";
import { allApi } from "../../api/allApi";
import { Button } from "../../components/Button";
import { EmptyState } from "../../components/EmptyState";
import { Icon } from "../../components/Icon";
import { Pager } from "../../components/Pager";
import { StatusChip } from "../../components/StatusChip";
import { orderStatusLabel, orderTone, paymentStatusLabel, paymentTone } from "../../components/orders/orderStatus";
import { lookupPolicy } from "../../config/lookup";
import { routes } from "../../config/routes";
import { useLookupSearch } from "../../hooks/useLookupSearch";
import { translate } from "../../translations";
import { dateTime, money } from "../../utils/format";


/** Server-searched, server-paged list of customer orders (administrators only). */
export function AdminOrderPanel({ onNavigate }) {
  const [page, setPage] = useState(1);
  const [query, setQuery] = useState("");
  const results = useLookupSearch((value) => allApi.browse.orders(value, page), query, {
    allowEmpty: true,
    scopeKey: String(page),
  });
  return (
    <div className="management-panel">
      <div className="data-grid">
        <div className="data-grid__toolbar">
          <div className="data-grid__title">
            <h3>{translate("mgmt.orders.find")}</h3>
          </div>
          <div className="data-grid__controls">
            <label className="grid-search">
              <span className="sr-only">{translate("mgmt.orders.find")}</span>
              <Icon name="search" size={18} />
              <input
                className="input"
                type="search"
                maxLength={lookupPolicy.maximumQueryLength}
                placeholder={translate("mgmt.orders.placeholder")}
                aria-describedby="mgmt-orders-find-hint"
                value={query}
                onChange={(event) => {
                  setQuery(event.target.value);
                  setPage(1);
                }}
              />
            </label>
            <Button variant="secondary" icon="refresh" onClick={results.refresh} disabled={results.loading || !results.canSearch}>
              {translate("mgmt.common.refresh")}
            </Button>
          </div>
        </div>
        <small className="field__hint" id="mgmt-orders-find-hint">
          {translate("mgmt.orders.findHint")}
        </small>
      </div>
      {results.loading && <p role="status">{translate("mgmt.orders.searching")}</p>}
      {results.error && (
        <p className="field__error" role="alert">
          {results.error}
        </p>
      )}
      {!results.loading && results.canSearch && !results.error && !results.items.length && (
        <EmptyState
          title={query.trim() ? translate("table.noMatches") : undefined}
          hint={translate(query.trim() ? "mgmt.orders.noMatch" : "mgmt.orders.none")}
          icon={query.trim() ? "search" : "inbox"}
        />
      )}
      <div className="lookup-results" aria-label={translate("mgmt.orders.results")}>
        {results.items.map((result) => (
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
      <Pager page={page} hasMore={results.hasMore} loading={results.loading} onChange={setPage} />
    </div>
  );
}
