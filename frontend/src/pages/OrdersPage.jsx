import { FilterDialog } from "../components/ui/FilterDialog";
import { OrderCard } from "../components/orders/OrderCard";
import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { Pagination } from "../components/ui/Pagination";
import { FormField, Select, TextInput } from "../components/ui/FormField";
import { orderStates } from "../constants/commerce";
import { routes } from "../constants/routes";
export function OrdersPage({ onNavigate }) {
  const [page, setPage] = useState(1),
    [hasMore, setHasMore] = useState(false),
    [query, setQuery] = useState(""),
    [status, setStatus] = useState(""),
    [orders, setOrders] = useState([]),
    [loading, setLoading] = useState(true),
    [error, setError] = useState(""),
    [revision, setRevision] = useState(0);
  const [draftStatus, setDraftStatus] = useState(status);
  useEffect(() => {
    let active = true;
    setLoading(true);
    const timer = setTimeout(
      () =>
        allApi.browse
          .mine({
            page,
            query,
            status,
          })
          .then(({ data }) => {
            if (active) {
              setOrders(data.items);
              setHasMore(data.hasMore);
              setError("");
            }
          })
          .catch((exception) => {
            if (active) setError(exception.message);
          })
          .finally(() => {
            if (active) setLoading(false);
          }),
      250,
    );
    return () => {
      active = false;
      clearTimeout(timer);
    };
  }, [page, query, status, revision]);
  return (
    <section className="section orders-page">
      <div className="breadcrumb">
        <button
          className="text-button"
          onClick={() => onNavigate(routes.profile)}
        >
          Your account
        </button>
        <span>›</span>
        <span>Your orders</span>
      </div>
      <div className="section-heading">
        <h1>Your orders</h1>
        <button
          className="text-button"
          disabled={loading}
          onClick={() => setRevision((value) => value + 1)}
        >
          Refresh orders
        </button>
      </div>
      <div className="orders-filters">
        <FormField label="Search orders">
          <TextInput
            type="search"
            maxLength={160}
            value={query}
            placeholder="Order number or product name"
            onChange={(event) => {
              setQuery(event.target.value);
              setPage(1);
            }}
          />
        </FormField>
        <FilterDialog active={Boolean(status)}>
          <form
            onSubmit={(event) => {
              event.preventDefault();
              setStatus(draftStatus);
              setPage(1);
            }}
          >
            <FormField label="Status">
              <Select
                value={draftStatus}
                placeholder="All statuses"
                options={orderStates.map((label, value) => ({
                  value,
                  label,
                }))}
                onChange={(event) => {
                  setDraftStatus(event.target.value);
                  setPage(1);
                }}
              />
            </FormField>
            <div className="workflow-actions">
              <button className="button button--primary">Apply filters</button>
              <button
                type="button"
                className="button button--secondary"
                onClick={() => {
                  setDraftStatus("");
                  setStatus("");
                  setPage(1);
                }}
              >
                Reset
              </button>
            </div>
          </form>
        </FilterDialog>
      </div>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {loading ? (
        <p role="status">Loading orders…</p>
      ) : (
        <div className="order-list">
          {orders.map((order) => (
            <OrderCard key={order.id} order={order} onNavigate={onNavigate} />
          ))}
        </div>
      )}
      {!loading && !orders.length && !error && (
        <div className="empty-state">No orders match your filters.</div>
      )}
      <Pagination
        page={page}
        hasMore={hasMore}
        loading={loading}
        onChange={setPage}
      />
    </section>
  );
}
