import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { useFormSubmit } from "../../hooks/useFormSubmit";
import { useListQuery } from "../../hooks/useListQuery";
import { translate } from "../../translations";
import { dateTime, money } from "../../utils/format";
import { toast } from "../../utils/toast";
import { Alert } from "../Alert";
import { Button } from "../Button";
import { CardListControls, CardListFooter } from "../CardListControls";
import { EmptyState } from "../EmptyState";
import { Checkbox, FormField, MultiSelect, Select, TextArea, TextInput } from "../FormField";
import { Modal } from "../Modal";
import { ModalFormActions } from "../ModalFormActions";
import { StatusFilter } from "../operations/StatusFilter";
import { Skeleton } from "../Skeleton";
import { StatusChip } from "../StatusChip";
import { ValidatedForm } from "../ValidatedForm";

const tones = { 0: "info", 1: "info", 2: "success", 3: "danger", 4: "warning" };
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
    <article className="card ord-return">
      <header>
        <strong>{item.productName} · {item.quantity}</strong>
        <StatusChip tone={tones[item.status] || "neutral"}>{translate("acct.returns.status." + item.status)}</StatusChip>
      </header>
      <p>{item.reason}</p>
      <small className="muted">
        {translate("acct.returns.requested", { date: dateTime(item.createdOn) })} ·{" "}
        {translate("acct.returns.estimated", { amount: money(item.estimatedRefund, item.currencyCode || currency) })}
      </small>
      {item.note && <p>{translate("acct.returns.shopResponse", { note: item.note })}</p>}
      {item.refundId && <p className="muted">{translate("acct.returns.refundLinked")}</p>}
      {item.history?.length > 0 && (
        <details>
          <summary>{translate("acct.returns.history")}</summary>
          <ol>
            {item.history.map((event, index) => (
              <li key={index}>
                {translate("acct.returns.status." + event.status)} · {dateTime(event.createdOn)} · {event.actorName}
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

function ReturnRequestForm({ orderId, eligible, onSaved, onCancel }) {
  const [itemId, setItemId] = useState(""),
    [quantity, setQuantity] = useState("1"),
    [reason, setReason] = useState("");
  const action = useFormSubmit();
  const selected = eligible.find((item) => item.orderItemId === itemId);
  return (
    <ValidatedForm
      errors={action.fieldErrors}
      onSubmit={(event) => {
        event.preventDefault();
        if (!selected) return;
        action.submit(async () => {
          await allApi.returns.create(orderId, { orderItemId: itemId, quantity: Number(quantity), reason: reason.trim() });
          toast.success(translate("acct.returns.sent"));
          await onSaved();
        });
      }}
    >
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("acct.quality.item")}>
          <Select
            name="orderItemId"
            required
            value={itemId}
            onChange={(event) => {
              const item = eligible.find((entry) => entry.orderItemId === event.target.value);
              setItemId(event.target.value);
              setQuantity(String(Math.min(1, item?.availableQuantity || 1)));
            }}
            options={eligible.map((item) => ({
              value: item.orderItemId,
              label: translate("acct.returns.option", { name: item.productName, shop: item.shopName, count: item.availableQuantity }),
            }))}
          />
        </FormField>
        {selected && (
          <>
            <Alert type="info">
              <p>{translate("acct.returns.windowEnds", { date: dateTime(selected.windowEndsAt) })}</p>
              <p>{selected.rules}</p>
              <p>{translate("acct.returns.collection", { value: selected.instructions })}</p>
            </Alert>
            <FormField label={translate("acct.returns.quantity")}>
              <TextInput name="quantity" required type="number" inputMode="decimal" min="0.001" max={selected.availableQuantity} step="0.001" value={quantity} onChange={(event) => setQuantity(event.target.value)} />
            </FormField>
          </>
        )}
        <FormField label={translate("acct.request.reason")}>
          <TextArea name="reason" required maxLength={500} value={reason} onChange={(event) => setReason(event.target.value)} />
        </FormField>
      </fieldset>
      <ModalFormActions busy={action.busy} busyLabel={translate("acct.request.submitting")} label={translate("acct.returns.submit")} error={action.error} disabled={!selected} onCancel={onCancel} />
    </ValidatedForm>
  );
}

export function CustomerReturns({ orderId, currency }) {
  const [overview, setOverview] = useState({ requests: [], eligibleItems: [] });
  const [revision, setRevision] = useState(0);
  const [busy, setBusy] = useState(false);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [requesting, setRequesting] = useState(false);
  useEffect(() => {
    let active = true;
    setLoading(true);
    setError("");
    allApi.returns
      .mine(orderId)
      .then(({ data }) => active && setOverview(data))
      .catch((exception) => active && setError(exception.message))
      .finally(() => active && setLoading(false));
    return () => {
      active = false;
    };
  }, [orderId, revision]);
  const refreshAll = () => setRevision((value) => value + 1);
  const requestRefund = async (item) => {
    setBusy(true);
    setError("");
    try {
      await allApi.returns.requestRefund(orderId, item.id);
      toast.success(translate("acct.returns.updatedMsg"));
      refreshAll();
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <section className="stack">
      <div className="row ord-modal-head">
        <p className="muted">{translate("acct.returns.note")}</p>
        <Button variant="secondary" size="small" icon="refresh" disabled={busy} loading={loading && Boolean(overview.requests.length)} onClick={refreshAll}>
          {translate("acct.returns.refresh")}
        </Button>
        <Button size="small" icon="plus" disabled={!overview.eligibleItems.length} onClick={() => setRequesting(true)}>
          {translate("acct.returns.request")}
        </Button>
      </div>
      {loading && !overview.requests.length && <Skeleton height={80} />}
      {error && <Alert type="error">{error}</Alert>}
      {overview.requests.map((item) => (
        <ReturnRow key={item.id} item={item} currency={currency}>
          {item.status === 2 && !item.refundId && item.estimatedRefund > 0 && (
            <Button disabled={busy} variant="secondary" size="small" onClick={() => requestRefund(item)}>
              {translate("acct.returns.requestRefund")}
            </Button>
          )}
        </ReturnRow>
      ))}
      {!loading && !overview.requests.length && !error && (
        <EmptyState icon="package" hint={overview.eligibleItems.length ? translate("acct.returns.none") : translate("acct.returns.notEligible")} />
      )}
      {requesting && (
        <Modal title={translate("acct.returns.request")} size="sm" onClose={() => setRequesting(false)}>
          <ReturnRequestForm
            orderId={orderId}
            eligible={overview.eligibleItems}
            onCancel={() => setRequesting(false)}
            onSaved={() => {
              setRequesting(false);
              refreshAll();
            }}
          />
        </Modal>
      )}
    </section>
  );
}

export function ShopReturnsPanel({ shops }) {
  const [shopId, setShopId] = useState(shops[0]?.id || "");
  const [policy, setPolicy] = useState(blankPolicy);
  const [products, setProducts] = useState([]);
  const [status, setStatus] = useState("");
  // The shop's return requests are searched, filtered, sorted and paged by the API.
  const requests = useListQuery(shopId ? "/api/shops/" + shopId + "/returns/page" : null, { filters: { status }, errorPage: false });
  const [notes, setNotes] = useState({});
  const [revision, setRevision] = useState(0);
  const [busy, setBusy] = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [fieldErrors, setFieldErrors] = useState({});
  const [fieldErrorsFor, setFieldErrorsFor] = useState("");
  useEffect(() => {
    setShopId((current) =>
      shops.some((shop) => shop.id === current) ? current : shops[0]?.id || "",
    );
  }, [shops]);
  useEffect(() => {
    let active = true;
    setError("");
    setPolicy(blankPolicy);
    setProducts([]);
    setLoading(Boolean(shopId));
    if (shopId)
      Promise.all([
        allApi.returns.policy(shopId),
        allApi.products.list(`shopId=${encodeURIComponent(shopId)}`),
      ])
        .then(([p, catalog]) => {
          if (active) {
            setPolicy(p.data);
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
  const act = async (operation, success, target = "policy") => {
    setBusy(true);
    setError("");
    setMessage("");
    setFieldErrors({});
    try {
      await operation();
      setMessage(success);
      setRevision((value) => value + 1);
      requests.reload();
    } catch (exception) {
      setError(exception.message);
      setFieldErrors(exception.fieldErrors || {});
      setFieldErrorsFor(target);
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
          label: translate("acct.returns.previous"),
        })),
    );
  return (
    <div className="management-panel">
      <h2>{translate("acct.returns.shopTitle")}</h2>
      <FormField label={translate("product.shop")}>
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
      {loading && <p role="status">{translate("acct.returns.loadingSetup")}</p>}
      {error && <Alert type="error">{error}</Alert>}
      {message && <Alert type="success">{message}</Alert>}
      {shopId && (
        <ValidatedForm
          className="form-card"
          errors={fieldErrorsFor === "policy" ? fieldErrors : {}}
          onSubmit={(event) => {
            event.preventDefault();
            act(
              () =>
                allApi.returns.savePolicy(shopId, {
                  ...policy,
                  windowDays: Number(policy.windowDays),
                }),
              translate("acct.returns.policySaved"),
            );
          }}
        >
          <h3>{translate("acct.returns.policy")}</h3>
          <fieldset disabled={busy || loading || !policy.canEdit}>
            <Checkbox
              name="enabled"
              label={translate("acct.returns.enable")}
              checked={policy.enabled}
              onChange={(event) =>
                setPolicy({ ...policy, enabled: event.target.checked })
              }
            />
            <FormField label={translate("acct.returns.window")}>
              <TextInput
                name="windowDays"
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
              <p>{translate("acct.returns.eligible")}</p>
              <MultiSelect
                options={productOptions}
                value={policy.productIds}
                onChange={(productIds) => setPolicy({ ...policy, productIds })}
              />
            </div>
            <FormField label={translate("acct.returns.rules")}>
              <TextArea
                name="rules"
                required={policy.enabled}
                maxLength={1000}
                value={policy.rules}
                onChange={(event) =>
                  setPolicy({ ...policy, rules: event.target.value })
                }
              />
            </FormField>
            <FormField label={translate("acct.returns.collectionLabel")}>
              <TextArea
                name="instructions"
                required={policy.enabled}
                maxLength={1000}
                value={policy.instructions}
                onChange={(event) =>
                  setPolicy({ ...policy, instructions: event.target.value })
                }
              />
            </FormField>
            <Button type="submit">{translate("acct.returns.savePolicy")}</Button>
          </fieldset>
          {!policy.canEdit && !loading && (
            <p className="muted">
              {translate("acct.returns.ownerOnly")}
            </p>
          )}
        </ValidatedForm>
      )}
      <h3>{translate("acct.returns.requests")}</h3>
      {shopId && (requests.totalCount > 0 || requests.query || status !== "") && (
        <CardListControls
          list={requests}
          title={translate("acct.returns.requests")}
          sorts={[
            { value: "createdOn", label: translate("mgmt.queue.created") },
            { value: "order", label: translate("mgmt.queue.order") },
            { value: "product", label: translate("acct.returns.product") },
            { value: "quantity", label: translate("acct.returns.quantity") },
            { value: "refund", label: translate("acct.returns.refundAmount") },
            { value: "status", label: translate("mgmt.shopOrders.status") },
          ]}
        >
          <StatusFilter value={status} onChange={setStatus} options={[0, 1, 2, 3, 4].map((index) => ({ value: String(index), label: translate("acct.returns.status." + index) }))} />
        </CardListControls>
      )}
      {requests.items.map((item) => (
        <ReturnRow key={item.id} item={item}>
          <p>{translate("acct.ord.number", { number: item.orderNumber })}</p>
          {[0, 1].includes(item.status) && (
            <ValidatedForm
              className="form-card"
              errors={fieldErrorsFor === item.id ? fieldErrors : {}}
              onSubmit={(event) => {
                event.preventDefault();
                act(
                  () =>
                    allApi.returns.update(shopId, item.id, {
                      status: item.status === 0 ? 1 : 2,
                      note: notes[item.id] || null,
                    }),
                  translate("acct.returns.updated"),
                  item.id,
                );
              }}
            >
              <FormField label={translate("acct.returns.reviewNote")}>
                <TextArea
                  name="note"
                  maxLength={500}
                  disabled={busy}
                  value={notes[item.id] || ""}
                  onChange={(event) =>
                    setNotes({ ...notes, [item.id]: event.target.value })
                  }
                />
              </FormField>
              <div className="workflow-actions">
                <Button type="submit" disabled={busy}>
                  {item.status === 0
                    ? translate("acct.returns.approve")
                    : translate("acct.returns.received")}
                </Button>
                <Button
                  type="button"
                  variant="secondary"
                  disabled={busy || !notes[item.id]?.trim()}
                  onClick={() =>
                    act(
                      () =>
                        allApi.returns.update(shopId, item.id, {
                          status: 3,
                          note: notes[item.id].trim(),
                        }),
                      translate("acct.returns.rejectedMsg"),
                      item.id,
                    )
                  }
                >
                  {translate("acct.returns.reject")}
                </Button>
              </div>
            </ValidatedForm>
          )}
        </ReturnRow>
      ))}
      {!loading && !requests.loading && !requests.items.length && (
        <p className="muted">{translate(requests.query || status !== "" ? "table.noMatches" : "acct.returns.noneShop")}</p>
      )}
      {shopId && <CardListFooter list={requests} />}
    </div>
  );
}
