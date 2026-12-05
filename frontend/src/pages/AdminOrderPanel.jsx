import { FieldActionRow } from "../components/ui/FieldActionRow";
import { useCallback, useEffect, useRef, useState } from "react";
import { Pagination } from "../components/ui/Pagination";
import { OrderSupport } from "../features/Support";
import { allApi } from "../apis/allApi";
import { OrderDocumentView } from "../features/OrderDocumentView";
import { Button } from "../components/ui/Button";
import { FormField, TextInput } from "../components/ui/FormField";
import { lookupPolicy } from "../constants/lookup";
import { useLookupSearch } from "../hooks/useLookupSearch";
import { dateTime, money } from "../utils/format";
import { orderStates, paymentStates } from "../constants/commerce";
export function AdminOrderPanel({
  initialOrderId = ""
}) {
  const [page, setPage] = useState(1);
  const [query, setQuery] = useState("");
  const [selectedId, setSelectedId] = useState(initialOrderId);
  const loadRevision = useRef(0);
  const results = useLookupSearch(value => allApi.browse.orders(value, page), query, {
    allowEmpty: true,
    scopeKey: String(page)
  });
  const [order, setOrder] = useState(null);
  const [receipt, setReceipt] = useState("");
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);
  const load = useCallback(async id => {
    const revision = ++loadRevision.current;
    setSelectedId(id);
    setReceipt("");
    setBusy(true);
    setError("");
    setOrder(null);
    setMessage("");
    try {
      const result = await allApi.orders.get(id);
      if (revision === loadRevision.current) setOrder(result.data);
    } catch (exception) {
      if (revision === loadRevision.current) setError(exception.message);
    } finally {
      if (revision === loadRevision.current) setBusy(false);
    }
  }, []);
  useEffect(() => {
    if (initialOrderId) load(initialOrderId);
    return () => {
      loadRevision.current++;
    };
  }, [initialOrderId, load]);
  const payment = order?.document?.payment;
  return <div className="management-panel"><h2>Customer orders & payments</h2><p className="muted">Choose a recent order, or search by order number, customer name, email or product name.</p>
    <FieldActionRow><FormField label="Find customer order" hint="Enter at least 2 characters to search, or leave blank for recent orders."><TextInput type="search" maxLength={lookupPolicy.maximumQueryLength} placeholder="For example: FC-…, Aryan, apples or email" value={query} onChange={event => {
          setQuery(event.target.value);
          setPage(1);
        }} /></FormField><Button variant="secondary" onClick={results.refresh} disabled={results.loading || !results.canSearch}>Refresh results</Button></FieldActionRow>
    {results.loading && <p role="status">Searching orders…</p>}
    {results.error && <p className="field__error" role="alert">{results.error}</p>}
    {!results.loading && results.canSearch && !results.error && !results.items.length && <p role="status">{query.trim() ? "No matching orders. Try another customer, product or order number." : "No customer orders yet."}</p>}
    <div className="lookup-results" aria-label="Customer order results">{results.items.map(result => <article className={`lookup-order ${selectedId === result.id ? "lookup-order--selected" : ""}`} key={result.id}>
      <div><strong>{result.orderNumber}</strong><span>{result.customerName || "Customer"}</span><small>{result.customerEmail}</small><small>{result.productName || "Order items"}{result.itemCount > 1 && ` + ${result.itemCount - 1} more`}</small><small>{dateTime(result.createdOn)}</small></div>
      <div><strong>{money(result.grandTotal, result.currencyCode)}</strong>{result.includedGstAmount != null && <small>Includes GST {money(result.includedGstAmount, result.currencyCode)}</small>}<span className="status-pill">{orderStates[result.orderStatus] || "Unknown"}</span><small>{paymentStates[result.paymentStatus] || "Unknown payment"}</small><Button disabled={busy} variant="secondary" onClick={() => load(result.id)}>{busy && selectedId === result.id ? "Opening…" : selectedId === result.id && order ? "Reload order" : "Open order"}</Button></div>
    </article>)}</div>
    <Pagination page={page} hasMore={results.hasMore} loading={results.loading} onChange={setPage} />
    {error && <p className="field__error" role="alert">{error}</p>}{message && <p role="status">{message}</p>}
    {order && <><OrderSupport orderId={order.id} allowCreate={false} /><h3>Order {order.orderNumber}</h3><p className="status-pill">{orderStates[order.orderStatus] || "Unknown"}</p>{order.document && <OrderDocumentView document={order.document} />}
      {order.orderStatus === 5 && payment?.method === 0 && payment.status === 0 && <form className="form-card security-card" onSubmit={async event => {
        event.preventDefault();
        setBusy(true);
        setError("");
        setMessage("");
        try {
          await allApi.orders.confirmCash(order.id, {
            receiptReference: receipt.trim()
          });
          setOrder((await allApi.orders.get(order.id)).data);
          setReceipt("");
          results.refresh();
          setMessage("Cash receipt recorded. The customer has been notified.");
        } catch (exception) {
          setError(exception.message);
        } finally {
          setBusy(false);
        }
      }}><h3>Record cash received</h3><FormField label="Receipt reference"><TextInput required maxLength={200} value={receipt} onChange={event => setReceipt(event.target.value)} /></FormField><Button disabled={busy || !receipt.trim()} type="submit">Confirm cash received</Button></form>}
    </>}
  </div>;
}