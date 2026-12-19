import { useState } from "react";
import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { CardListControls, CardListFooter } from "../../components/CardListControls";
import { EmptyState } from "../../components/EmptyState";
import { FilterPanel } from "../../components/FilterPanel";
import { DatePicker, FormField, Select } from "../../components/FormField";
import { OrderCard } from "../../components/orders/OrderCard";
import { orderStatusLabel } from "../../components/orders/orderStatus";
import { Skeleton } from "../../components/Skeleton";
import { orderStates } from "../../config/commerce";
import { routes } from "../../config/routes";
import { useListQuery } from "../../hooks/useListQuery";
import { translate } from "../../translations";

/** The customer's orders: search, status and date filters, sort and paging are all done by the API (api/orders/page). */
export function OrdersPage({ onNavigate }) {
  const [status, setStatus] = useState("");
  const [from, setFrom] = useState("");
  const [to, setTo] = useState("");
  const list = useListQuery("/api/orders/page", { filters: { status, from, to } });
  const orders = list.items;
  const filterCount = (status !== "" ? 1 : 0) + (from ? 1 : 0) + (to ? 1 : 0);
  const filtered = Boolean(list.query.trim()) || filterCount > 0;
  const first = list.loading && !orders.length && !list.error;
  const clear = () => {
    setStatus("");
    setFrom("");
    setTo("");
    list.setQuery("");
  };

  return (
    <section className="section ord-page">
      <header className="acct-head">
        <div className="acct-head__text">
          <p className="eyebrow">{translate("acct.profile.eyebrow")}</p>
          <h1>{translate("nav.orders")}</h1>
          <p className="muted">{translate("acct.ord.subtitle")}</p>
        </div>
        <div className="acct-head__actions">
          <Button variant="secondary" icon="refresh" loading={list.loading && orders.length > 0} onClick={list.reload}>
            {translate("acct.ord.refresh")}
          </Button>
        </div>
      </header>

      {(list.totalCount > 0 || filtered) && (
        <CardListControls
          list={list}
          title={translate("nav.orders")}
          sorts={[
            { value: "createdOn", label: translate("mgmt.queue.created") },
            { value: "number", label: translate("mgmt.shopOrders.order") },
            { value: "status", label: translate("acct.ord.status") },
            { value: "payment", label: translate("acct.ord.payment") },
            { value: "total", label: translate("acct.ord.total") },
          ]}
        >
          <FilterPanel count={filterCount}>
            <FormField label={translate("acct.ord.status")}>
              <Select
                value={status}
                placeholder={translate("acct.ord.allStatuses")}
                options={orderStates.map((value) => ({ value, label: orderStatusLabel(value) }))}
                onChange={(event) => setStatus(event.target.value)}
              />
            </FormField>
            <div className="form-grid">
              <FormField label={translate("acct.ord.from")}>
                <DatePicker value={from} max={to || undefined} onChange={(event) => setFrom(event.target.value)} />
              </FormField>
              <FormField label={translate("acct.ord.to")}>
                <DatePicker value={to} min={from || undefined} onChange={(event) => setTo(event.target.value)} />
              </FormField>
            </div>
            <p className="muted">{translate("acct.ord.dateHint")}</p>
            <Button variant="secondary" disabled={!filtered} onClick={clear}>{translate("acct.ord.clear")}</Button>
          </FilterPanel>
        </CardListControls>
      )}

      {list.error && !orders.length && <Alert type="error">{list.error.message}</Alert>}
      {first && (
        <div className="ord-list" aria-busy="true">
          {[0, 1, 2].map((index) => <Skeleton key={index} height={260} radius="18px" />)}
        </div>
      )}
      {!first && !orders.length && (
        <EmptyState
          icon="package"
          title={filtered ? translate("table.noMatches") : translate("common.noData")}
          hint={filtered ? translate("acct.ord.noMatches") : translate("acct.ord.empty")}
        >
          {filtered ? (
            <Button variant="secondary" onClick={clear}>{translate("acct.ord.clear")}</Button>
          ) : (
            <Button onClick={() => onNavigate(routes.products)}>{translate("home.browse")}</Button>
          )}
        </EmptyState>
      )}
      <div className="ord-list">
        {orders.map((order) => (
          <OrderCard key={order.id} order={order} onNavigate={onNavigate} />
        ))}
      </div>
      <CardListFooter list={list} />
    </section>
  );
}
