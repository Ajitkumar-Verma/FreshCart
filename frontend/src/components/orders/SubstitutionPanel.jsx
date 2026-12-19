import { FormField, Select } from "../ui/FormField";
import { translate } from "../../translations";
import { useEffect, useState } from "react";
import { httpClient } from "../../apis/httpClient";
import { allApi } from "../../apis/allApi";
import { money } from "../../utils/format";
import { Button } from "../ui/Button";
import { PackedWeightProposalForm } from "./PackedWeightProposalForm";

export function SubstitutionPanel({
  shipmentId,
  items = [],
  shopId,
  currency = "INR",
}) {
  const [proposals, setProposals] = useState([]),
    [products, setProducts] = useState([]);
  const [variants, setVariants] = useState([]),
    [itemId, setItemId] = useState("");
  const [productId, setProductId] = useState(""),
    [variantId, setVariantId] = useState("");
  const [reason, setReason] = useState(""),
    [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  const url = `/api/shipments/${shipmentId}/substitutions`;
  const load = async () =>
    setProposals(
      (await httpClient.get(url, { suppressErrorToast: true })).data || [],
    );
  useEffect(() => {
    load().catch((exception) => setError(exception.message));
  }, [shipmentId]);
  useEffect(() => {
    if (shopId)
      allApi.products
        .list(new URLSearchParams({ shopId }).toString())
        .then((result) =>
          setProducts(
            (result.data || []).map((product) => ({
              ...product,
              id: product.productId || product.id,
            })),
          ),
        )
        .catch((exception) => setError(exception.message));
  }, [shopId]);
  useEffect(() => {
    setVariantId("");
    setVariants([]);
    if (productId)
      allApi.variants
        .list(productId)
        .then((result) => setVariants(result.data || []))
        .catch(() => {});
  }, [productId]);
  const act = async (operation) => {
    setBusy(true);
    setError("");
    try {
      await operation();
      await load();
      window.dispatchEvent(new Event("freshcart:order-revised"));
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <section className="substitution-panel">
      <h3>Product alternatives</h3>
      <p className="muted">
        Review the price and revised order total before approving. Approval
        creates a revised invoice. Extra balances require collection; refund
        requests remain pending until settled.
      </p>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {proposals.map((proposal) => (
        <article className="card" key={proposal.id}>
          <strong>
            {proposal.originalProductName} → {proposal.productName}
          </strong>
          <p>
            {proposal.quantity} {proposal.unitName} ·{" "}
            {money(proposal.unitPrice, currency)} each · GST included{" "}
            {proposal.gstRate}%
          </p>
          <p>
            Order total: {money(proposal.previousGrandTotal, currency)} →{" "}
            <strong>{money(proposal.proposedGrandTotal, currency)}</strong>
          </p>
          <p>{proposal.reason}</p>
          <p role="status">
            {
              [
                "Waiting for customer",
                "Approved — invoice revised and stock allocated",
                "Declined",
              ][proposal.status]
            }
          </p>
          {!shopId && proposal.status === 0 && (
            <div className="workflow-actions no-print">
              <Button
                disabled={busy}
                onClick={() =>
                  act(() =>
                    httpClient.put(
                      `${url}/${proposal.id}/decision`,
                      { approve: true },
                      { suppressErrorToast: true },
                    ),
                  )
                }
              >
                Approve alternative and revised total
              </Button>
              <Button
                variant="secondary"
                disabled={busy}
                onClick={() =>
                  act(() =>
                    httpClient.put(
                      `${url}/${proposal.id}/decision`,
                      { approve: false },
                      { suppressErrorToast: true },
                    ),
                  )
                }
              >
                Decline
              </Button>
            </div>
          )}
        </article>
      ))}
      {shopId && items.some((item) => item.substitutionPreference > 0) && (
        <details>
          <summary>Propose an alternative</summary>
          <form
            className="form-card"
            onSubmit={(event) => {
              event.preventDefault();
              act(() =>
                httpClient.post(
                  url,
                  { orderItemId: itemId, productVariantId: variantId, reason },
                  { suppressErrorToast: true },
                ),
              );
            }}
          >
            <FormField label={translate("substitution.original") }>
              <Select
                required
                className="input"
                value={itemId}
                onChange={(event) => setItemId(event.target.value)}
              >
                <option value="">Select item</option>
                {items
                  .filter((item) => item.substitutionPreference > 0)
                  .map((item) => (
                    <option value={item.id} key={item.id}>
                      {item.productName}
                    </option>
                  ))}
              </Select>
            </FormField>
            <FormField label={translate("substitution.alternative") }>
              <Select
                required
                className="input"
                value={productId}
                onChange={(event) => setProductId(event.target.value)}
              >
                <option value="">Select product</option>
                {products.map((product) => (
                  <option key={product.id} value={product.id}>
                    {product.name}
                  </option>
                ))}
              </Select>
            </FormField>
            <FormField label={translate("substitution.pack") }>
              <Select
                required
                className="input"
                value={variantId}
                onChange={(event) => setVariantId(event.target.value)}
              >
                <option value="">Select pack</option>
                {variants.map((variant) => (
                  <option key={variant.id} value={variant.id}>
                    {variant.unitName} ·{" "}
                    {money(variant.unitPrice, variant.currencyCode)}
                  </option>
                ))}
              </Select>
            </FormField>
            <label>
              Reason
              <textarea
                required
                maxLength={500}
                className="input"
                value={reason}
                onChange={(event) => setReason(event.target.value)}
              />
            </label>
            <Button disabled={busy || !variantId || !itemId}>
              Send proposal
            </Button>
          </form>
        </details>
      )}
      {shopId && (
        <PackedWeightProposalForm
          shipmentId={shipmentId}
          items={items}
          onSaved={load}
        />
      )}
      {!proposals.length && (
        <p className="muted">No alternatives or weight adjustments proposed.</p>
      )}
    </section>
  );
}
