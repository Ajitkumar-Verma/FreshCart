import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { httpClient } from "../../api/httpClient";
import { PackedWeightProposalForm } from "../../forms/PackedWeightProposalForm";
import { useFormSubmit } from "../../hooks/useFormSubmit";
import { translate } from "../../translations";
import { money } from "../../utils/format";
import { Alert } from "../Alert";
import { Button } from "../Button";
import { FormField, Select, TextArea } from "../FormField";
import { Modal } from "../Modal";
import { ModalFormActions } from "../ModalFormActions";
import { StatusChip } from "../StatusChip";
import { ValidatedForm } from "../ValidatedForm";

const tones = ["warning", "success", "danger"];

/** Shop form: propose an alternative product pack for an item the customer allowed to substitute. */
function ProposalForm({ url, items, products, onSaved, onCancel }) {
  const [itemId, setItemId] = useState(""),
    [productId, setProductId] = useState(""),
    [variantId, setVariantId] = useState(""),
    [variants, setVariants] = useState([]),
    [reason, setReason] = useState("");
  const action = useFormSubmit();
  useEffect(() => {
    setVariantId("");
    setVariants([]);
    if (productId)
      allApi.variants
        .list(productId)
        .then((result) => setVariants(result.data || []))
        .catch(() => {});
  }, [productId]);
  return (
    <ValidatedForm
      errors={action.fieldErrors}
      onSubmit={(event) => {
        event.preventDefault();
        action.submit(async () => {
          await httpClient.post(url, { orderItemId: itemId, productVariantId: variantId, reason }, { suppressErrorToast: true });
          await onSaved();
        });
      }}
    >
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("substitution.original")}>
          <Select
            name="orderItemId"
            required
            value={itemId}
            placeholder={translate("acct.sub.selectItem")}
            onChange={(event) => setItemId(event.target.value)}
            options={items.filter((item) => item.substitutionPreference > 0).map((item) => ({ value: item.id, label: item.productName }))}
          />
        </FormField>
        <FormField label={translate("substitution.alternative")}>
          <Select
            name="productId"
            required
            value={productId}
            placeholder={translate("acct.sub.selectProduct")}
            onChange={(event) => setProductId(event.target.value)}
            options={products.map((product) => ({ value: product.id, label: product.name }))}
          />
        </FormField>
        <FormField label={translate("substitution.pack")}>
          <Select
            name="productVariantId"
            required
            value={variantId}
            placeholder={translate("acct.sub.selectPack")}
            onChange={(event) => setVariantId(event.target.value)}
            options={variants.map((variant) => ({ value: variant.id, label: `${variant.unitName} · ${money(variant.unitPrice, variant.currencyCode)}` }))}
          />
        </FormField>
        <FormField label={translate("acct.request.reason")}>
          <TextArea name="reason" required maxLength={500} value={reason} onChange={(event) => setReason(event.target.value)} />
        </FormField>
      </fieldset>
      <ModalFormActions busy={action.busy} busyLabel={translate("acct.request.submitting")} label={translate("acct.sub.send")} error={action.error} disabled={!variantId || !itemId} onCancel={onCancel} />
    </ValidatedForm>
  );
}

export function SubstitutionPanel({ shipmentId, items = [], shopId, currency = "INR" }) {
  const [proposals, setProposals] = useState([]),
    [products, setProducts] = useState([]),
    [busy, setBusy] = useState(false),
    [error, setError] = useState(""),
    [proposing, setProposing] = useState(false);
  const url = `/api/shipments/${shipmentId}/substitutions`;
  const load = async () => setProposals((await httpClient.get(url, { suppressErrorToast: true })).data || []);
  useEffect(() => {
    load().catch((exception) => setError(exception.message));
  }, [shipmentId]);
  useEffect(() => {
    if (shopId)
      allApi.products
        .list(new URLSearchParams({ shopId }).toString())
        .then((result) => setProducts((result.data || []).map((product) => ({ ...product, id: product.productId || product.id }))))
        .catch((exception) => setError(exception.message));
  }, [shopId]);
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
  const decide = (proposal, approve) =>
    act(() => httpClient.put(`${url}/${proposal.id}/decision`, { approve }, { suppressErrorToast: true }));
  const canPropose = shopId && items.some((item) => item.substitutionPreference > 0);
  if (!proposals.length && !canPropose && !shopId && !error) return null;
  return (
    <section className="ord-substitution">
      <header className="row ord-modal-head">
        <h3>{translate("acct.sub.title")}</h3>
        {canPropose && <Button variant="secondary" size="small" icon="plus" onClick={() => setProposing(true)}>{translate("acct.sub.propose")}</Button>}
      </header>
      <p className="muted">{translate("acct.sub.note")}</p>
      {error && <Alert type="error">{error}</Alert>}
      {proposals.map((proposal) => (
        <article className="card ord-proposal" key={proposal.id}>
          <header>
            <strong>{proposal.originalProductName} → {proposal.productName}</strong>
            <StatusChip tone={tones[proposal.status] || "neutral"}>{translate("acct.sub.status." + proposal.status)}</StatusChip>
          </header>
          <p>
            {proposal.quantity} {proposal.unitName} · {translate("acct.ord.each", { price: money(proposal.unitPrice, currency) })} ·{" "}
            {translate("acct.sub.gst", { rate: proposal.gstRate })}
          </p>
          <p>
            {translate("acct.sub.total")}: {money(proposal.previousGrandTotal, currency)} → <strong>{money(proposal.proposedGrandTotal, currency)}</strong>
          </p>
          <p className="muted">{proposal.reason}</p>
          {!shopId && proposal.status === 0 && (
            <div className="workflow-actions no-print">
              <Button disabled={busy} onClick={() => decide(proposal, true)}>{translate("acct.sub.approve")}</Button>
              <Button variant="secondary" disabled={busy} onClick={() => decide(proposal, false)}>{translate("acct.sub.decline")}</Button>
            </div>
          )}
        </article>
      ))}
      {shopId && <PackedWeightProposalForm shipmentId={shipmentId} items={items} onSaved={load} />}
      {!proposals.length && <p className="muted">{translate("acct.sub.none")}</p>}
      {proposing && (
        <Modal title={translate("acct.sub.propose")} size="sm" onClose={() => setProposing(false)}>
          <ProposalForm
            url={url}
            items={items}
            products={products}
            onCancel={() => setProposing(false)}
            onSaved={async () => {
              await load();
              window.dispatchEvent(new Event("freshcart:order-revised"));
              setProposing(false);
            }}
          />
        </Modal>
      )}
    </section>
  );
}
