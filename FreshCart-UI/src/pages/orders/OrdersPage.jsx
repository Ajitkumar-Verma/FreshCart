import { useEffect, useState } from "react";
import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { EmptyState } from "../../components/EmptyState";
import { FilterPanel } from "../../components/FilterPanel";
import { DatePicker, FormField, Select } from "../../components/FormField";
import { Icon } from "../../components/Icon";
import { OrderCard } from "../../components/orders/OrderCard";
import { orderStatusLabel } from "../../components/orders/orderStatus";
import { Pager } from "../../components/Pager";
import { Skeleton } from "../../components/Skeleton";
import { orderStates } from "../../config/commerce";
import { routes } from "../../config/routes";
import { usePagedResource } from "../../hooks/usePagedResource";
import { translate } from "../../translations";

const day = (value) => new Date(String(value).slice(0, 10) + "T00:00:00").getTime();

export function OrdersPage({ onNavigate }) {
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState("");
  const [query, setQuery] = useState("");
  const [status, setStatus] = useState("");
  const [from, setFrom] = useState("");
  const [to, setTo] = useState("");

  // Search waits for a short pause and any filter change returns to page 1.
  useEffect(() => {
    const timer = setTimeout(() => {
      setQuery(search.trim());
      setPage(1);
    }, 300);
    return () => clearTimeout(timer);
  }, [search]);

  const resource = usePagedResource("/api/orders/page", { page, query, status }, { errorPage: true });
  const data = resource.data;
  const orders = (data?.items || []).filter(
    (order) => (!from || day(order.createdOn) >= day(from)) && (!to || day(order.createdOn) <= day(to)),
  );
  const filterCount = (status !== "" ? 1 : 0) + (from ? 1 : 0) + (to ? 1 : 0);
  const filtered = Boolean(query) || filterCount > 0;
  const first = resource.loading && !data;
  const clear = () => {
    setStatus("");
    setFrom("");
    setTo("");
    setSearch("");
    setQuery("");
    setPage(1);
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
          <Button variant="secondary" icon="refresh" loading={resource.loading && Boolean(data)} onClick={resource.refresh}>
            {translate("acct.ord.refresh")}
          </Button>
        </div>
      </header>

      <div className="ord-toolbar">
        <div className="grid-search">
          <Icon name="search" size={18} />
          <input
            className="input"
            type="search"
            maxLength={160}
            value={search}
            placeholder={translate("acct.ord.searchPlaceholder")}
            aria-label={translate("acct.ord.search")}
            onChange={(event) => setSearch(event.target.value)}
          />
        </div>
        <FilterPanel count={filterCount}>
          <FormField label={translate("acct.ord.status")}>
            <Select
              value={status}
              placeholder={translate("acct.ord.allStatuses")}
              options={orderStates.map((label, value) => ({ value, label: orderStatusLabel(value) }))}
              onChange={(event) => {
                setStatus(event.target.value);
                setPage(1);
              }}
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
      </div>

      {resource.error && !data && <Alert type="error">{resource.error.message}</Alert>}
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
      <Pager page={page} hasMore={Boolean(data?.hasMore)} loading={resource.loading} onChange={setPage} />
    </section>
  );
}
