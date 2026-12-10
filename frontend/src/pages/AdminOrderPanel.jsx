import { FieldActionRow } from "../components/ui/FieldActionRow";
import { useState } from "react";
import { Pagination } from "../components/ui/Pagination";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { FormField, TextInput } from "../components/ui/FormField";
import { lookupPolicy } from "../constants/lookup";
import { useLookupSearch } from "../hooks/useLookupSearch";
import { dateTime, money } from "../utils/format";
import { orderStates, paymentStates } from "../constants/commerce";
import { routes } from "../constants/routes";
export function AdminOrderPanel({ onNavigate }) {
  const [page, setPage] = useState(1);
  const [query, setQuery] = useState("");
  const results = useLookupSearch(
    (value) => allApi.browse.orders(value, page),
    query,
    {
      allowEmpty: true,
      scopeKey: String(page),
    },
  );
  return (
    <div className="management-panel">
      <h2>Customer orders & payments</h2>
      <p className="muted">
        Choose a recent order, or search by order number, customer name, email
        or product name.
      </p>
      <FieldActionRow>
        <FormField
          label="Find customer order"
          hint="Enter at least 2 characters to search, or leave blank for recent orders."
        >
          <TextInput
            type="search"
            maxLength={lookupPolicy.maximumQueryLength}
            placeholder="For example: FC-…, Aryan, apples or email"
            value={query}
            onChange={(event) => {
              setQuery(event.target.value);
              setPage(1);
            }}
          />
        </FormField>
        <Button
          variant="secondary"
          onClick={results.refresh}
          disabled={results.loading || !results.canSearch}
        >
          Refresh results
        </Button>
      </FieldActionRow>
      {results.loading && <p role="status">Searching orders…</p>}
      {results.error && (
        <p className="field__error" role="alert">
          {results.error}
        </p>
      )}
      {!results.loading &&
        results.canSearch &&
        !results.error &&
        !results.items.length && (
          <p role="status">
            {query.trim()
              ? "No matching orders. Try another customer, product or order number."
              : "No customer orders yet."}
          </p>
        )}
      <div className="lookup-results" aria-label="Customer order results">
        {results.items.map((result) => (
          <article className="lookup-order" key={result.id}>
            <div>
              <strong>{result.orderNumber}</strong>
              <span>{result.customerName || "Customer"}</span>
              <small>{result.customerEmail}</small>
              <small>
                {result.productName || "Order items"}
                {result.itemCount > 1 && ` + ${result.itemCount - 1} more`}
              </small>
              <small>{dateTime(result.createdOn)}</small>
            </div>
            <div>
              <strong>{money(result.grandTotal, result.currencyCode)}</strong>
              {result.includedGstAmount != null && (
                <small>
                  Includes GST{" "}
                  {money(result.includedGstAmount, result.currencyCode)}
                </small>
              )}
              <span className="status-pill">
                {orderStates[result.orderStatus] || "Unknown"}
              </span>
              <small>
                {paymentStates[result.paymentStatus] || "Unknown payment"}
              </small>
              <Button
                variant="secondary"
                onClick={() =>
                  onNavigate(routes.managedOrderPrefix + result.id)
                }
              >
                Open order
              </Button>
            </div>
          </article>
        ))}
      </div>
      <Pagination
        page={page}
        hasMore={results.hasMore}
        loading={results.loading}
        onChange={setPage}
      />
    </div>
  );
}
