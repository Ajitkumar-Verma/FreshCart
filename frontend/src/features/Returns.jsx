import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import {
  FormField,
  MultiSelect,
  Select,
  TextArea,
  TextInput,
} from "../components/ui/FormField";
import { dateTime, money } from "../utils/format";

const states = {
  0: "Requested",
  1: "Approved",
  2: "Received",
  3: "Rejected",
  4: "Refund requested",
};
const blankPolicy = {
  enabled: false,
  windowDays: 0,
  instructions: "",
  rules: "",
  productIds: [],
  canEdit: false,
};

function ReturnRow({ item, currency = "INR", children }) {
  return (
    <article className="management-panel">
      <strong>
        {item.productName} · {item.quantity} · {states[item.status]}
      </strong>
      <p>{item.reason}</p>
      <small>
        Requested {dateTime(item.createdOn)} · Estimated item refund{" "}
        {money(item.estimatedRefund, item.currencyCode || currency)}
      </small>
      {item.note && <p>Shop response: {item.note}</p>}
      {item.refundId && (
        <p>
          A pending refund is linked. Check Refund progress for its financial
          outcome.
        </p>
      )}
      {item.history?.length > 0 && (
        <details>
          <summary>Return history</summary>
          <ol>
            {item.history.map((event, index) => (
              <li key={index}>
                {states[event.status]} · {dateTime(event.createdOn)} ·{" "}
                {event.actorName}
                {event.note && <p>{event.note}</p>}
              </li>
            ))}
          </ol>
        </details>
      )}
      {children}
    </article>
  );
}

export function CustomerReturns({ orderId, currency }) {
  const [overview, setOverview] = useState({ requests: [], eligibleItems: [] });
  const [itemId, setItemId] = useState("");
  const [quantity, setQuantity] = useState("1");
  const [reason, setReason] = useState("");
  const [revision, setRevision] = useState(0);
  const [busy, setBusy] = useState(false);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  useEffect(() => {
    let active = true;
    setLoading(true);
    setError("");
    allApi.returns
      .mine(orderId)
      .then(({ data }) => {
        if (active) {
          setOverview(data);
          setItemId((current) =>
            data.eligibleItems.some((item) => item.orderItemId === current)
              ? current
              : "",
          );
        }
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
  }, [orderId, revision]);
  const selected = overview.eligibleItems.find(
    (item) => item.orderItemId === itemId,
  );
  const act = async (operation) => {
    setBusy(true);
    setError("");
    setMessage("");
    try {
      await operation();
      setMessage("Return request updated.");
      setRevision((value) => value + 1);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <section className="management-panel">
      <div className="panel-heading">
        <h3>Returns</h3>
        <Button
          variant="secondary"
          disabled={busy || loading}
          onClick={() => setRevision((value) => value + 1)}
        >
          Refresh returns
        </Button>
      </div>
      {loading && <p role="status">Loading return eligibility…</p>}
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {message && <p role="status">{message}</p>}
      {overview.requests.map((item) => (
        <ReturnRow key={item.id} item={item} currency={currency}>
          {item.status === 2 && !item.refundId && item.estimatedRefund > 0 && (
            <Button
              disabled={busy}
              variant="secondary"
              onClick={() =>
                act(() => allApi.returns.requestRefund(orderId, item.id))
              }
            >
              Request available refund
            </Button>
          )}
        </ReturnRow>
      ))}
      {overview.eligibleItems.length > 0 ? (
        <form
          className="form-card"
          onSubmit={(event) => {
            event.preventDefault();
            if (busy || !selected) return;
            act(async () => {
              await allApi.returns.create(orderId, {
                orderItemId: itemId,
                quantity: Number(quantity),
                reason: reason.trim(),
              });
              setReason("");
            });
          }}
        >
          <h4>Request an item return</h4>
          <FormField label="Delivered item">
            <Select
              required
              disabled={busy}
              value={itemId}
              onChange={(event) => {
                const item = overview.eligibleItems.find(
                  (item) => item.orderItemId === event.target.value,
                );
                setItemId(event.target.value);
                setQuantity(String(Math.min(1, item?.availableQuantity || 1)));
              }}
              options={overview.eligibleItems.map((item) => ({
                value: item.orderItemId,
                label: `${item.productName} · ${item.shopName} · ${item.availableQuantity} available`,
              }))}
            />
          </FormField>
          {selected && (
            <>
              <p>Return window ends {dateTime(selected.windowEndsAt)}</p>
              <p>{selected.rules}</p>
              <p>Collection instructions: {selected.instructions}</p>
              <FormField label="Quantity">
                <TextInput
                  required
                  disabled={busy}
                  type="number"
                  min="0.001"
                  max={selected.availableQuantity}
                  step="0.001"
                  value={quantity}
                  onChange={(event) => setQuantity(event.target.value)}
                />
              </FormField>
            </>
          )}
          <FormField label="Reason">
            <TextArea
              required
              disabled={busy}
              maxLength={500}
              value={reason}
              onChange={(event) => setReason(event.target.value)}
            />
          </FormField>
          <Button disabled={busy || !selected} type="submit">
            Submit return request
          </Button>
        </form>
      ) : (
        !loading && (
          <p className="muted">
            No items currently meet the shop's configured return policy and
            delivery window. Contact the shop through order support if you need
            help.
          </p>
        )
      )}
      <small>
        A return request is subject to shop review. Receiving goods does not
        itself transfer money or restock perishable items.
      </small>
    </section>
  );
}

export function ShopReturnsPanel({ shops }) {
  const [shopId, setShopId] = useState(shops[0]?.id || "");
  const [policy, setPolicy] = useState(blankPolicy);
  const [products, setProducts] = useState([]);
  const [requests, setRequests] = useState([]);
  const [notes, setNotes] = useState({});
  const [revision, setRevision] = useState(0);
  const [busy, setBusy] = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  useEffect(() => {
    setShopId((current) =>
      shops.some((shop) => shop.id === current) ? current : shops[0]?.id || "",
    );
  }, [shops]);
  useEffect(() => {
    let active = true;
    setError("");
    setPolicy(blankPolicy);
    setRequests([]);
    setProducts([]);
    setLoading(Boolean(shopId));
    if (shopId)
      Promise.all([
        allApi.returns.policy(shopId),
        allApi.returns.shop(shopId),
        allApi.products.list(`shopId=${encodeURIComponent(shopId)}`),
      ])
        .then(([p, r, catalog]) => {
          if (active) {
            setPolicy(p.data);
            setRequests(r.data || []);
            setProducts([
              ...new Map(
                (catalog.data || []).map((item) => [item.productId, item]),
              ).values(),
            ]);
          }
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
  }, [shopId, revision]);
  const act = async (operation, success) => {
    setBusy(true);
    setError("");
    setMessage("");
    try {
      await operation();
      setMessage(success);
      setRevision((value) => value + 1);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  const productOptions = products
    .map((item) => ({ value: item.productId, label: item.name }))
    .concat(
      policy.productIds
        .filter((id) => !products.some((item) => item.productId === id))
        .map((id) => ({
          value: id,
          label: "Previously selected product (not listed)",
        })),
    );
  return (
    <div className="management-panel">
      <h2>Shop returns</h2>
      <FormField label="Shop">
        <Select
          disabled={busy}
          value={shopId}
          onChange={(event) => {
            setShopId(event.target.value);
            setMessage("");
          }}
          options={shops.map((shop) => ({ value: shop.id, label: shop.name }))}
        />
      </FormField>
      {loading && <p role="status">Loading return setup…</p>}
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {message && <p role="status">{message}</p>}
      {shopId && (
        <form
          className="form-card"
          onSubmit={(event) => {
            event.preventDefault();
            act(
              () =>
                allApi.returns.savePolicy(shopId, {
                  ...policy,
                  windowDays: Number(policy.windowDays),
                }),
              "Return policy saved.",
            );
          }}
        >
          <h3>Return policy</h3>
          <fieldset disabled={busy || loading || !policy.canEdit}>
            <label className="check-row">
              <input
                type="checkbox"
                checked={policy.enabled}
                onChange={(event) =>
                  setPolicy({ ...policy, enabled: event.target.checked })
                }
              />
              Enable returns for selected products
            </label>
            <FormField label="Window after delivery (days)">
              <TextInput
                required={policy.enabled}
                type="number"
                min={policy.enabled ? 1 : 0}
                max="365"
                value={policy.windowDays}
                onChange={(event) =>
                  setPolicy({ ...policy, windowDays: event.target.value })
                }
              />
            </FormField>
            <div>
              <p>Eligible products</p>
              <MultiSelect
                options={productOptions}
                value={policy.productIds}
                onChange={(productIds) => setPolicy({ ...policy, productIds })}
              />
            </div>
            <FormField label="Return rules">
              <TextArea
                required={policy.enabled}
                maxLength={1000}
                value={policy.rules}
                onChange={(event) =>
                  setPolicy({ ...policy, rules: event.target.value })
                }
              />
            </FormField>
            <FormField label="Collection instructions">
              <TextArea
                required={policy.enabled}
                maxLength={1000}
                value={policy.instructions}
                onChange={(event) =>
                  setPolicy({ ...policy, instructions: event.target.value })
                }
              />
            </FormField>
            <Button type="submit">Save policy</Button>
          </fieldset>
          {!policy.canEdit && !loading && (
            <p className="muted">
              Only the shop owner, Manager or administrator can change this
              policy.
            </p>
          )}
        </form>
      )}
      <h3>Return requests</h3>
      {requests.map((item) => (
        <ReturnRow key={item.id} item={item}>
          <p>Order {item.orderNumber}</p>
          {[0, 1].includes(item.status) && (
            <div className="form-card">
              <FormField label="Customer-facing review note">
                <TextArea
                  maxLength={500}
                  disabled={busy}
                  value={notes[item.id] || ""}
                  onChange={(event) =>
                    setNotes({ ...notes, [item.id]: event.target.value })
                  }
                />
              </FormField>
              <div className="workflow-actions">
                <Button
                  disabled={busy}
                  onClick={() =>
                    act(
                      () =>
                        allApi.returns.update(shopId, item.id, {
                          status: item.status === 0 ? 1 : 2,
                          note: notes[item.id] || null,
                        }),
                      "Return updated.",
                    )
                  }
                >
                  {item.status === 0
                    ? "Approve return"
                    : "Record goods received"}
                </Button>
                <Button
                  variant="secondary"
                  disabled={busy || !notes[item.id]?.trim()}
                  onClick={() =>
                    act(
                      () =>
                        allApi.returns.update(shopId, item.id, {
                          status: 3,
                          note: notes[item.id].trim(),
                        }),
                      "Return rejected with explanation.",
                    )
                  }
                >
                  Reject
                </Button>
              </div>
            </div>
          )}
        </ReturnRow>
      ))}
      {!loading && !requests.length && (
        <p className="muted">No return requests for this shop.</p>
      )}
    </div>
  );
}
