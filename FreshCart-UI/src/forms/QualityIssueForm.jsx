import { useEffect, useRef, useState } from "react";
import { qualityApi } from "../api/qualityApi";
import { Alert } from "../components/Alert";
import { FormField, Select, TextArea, TextInput } from "../components/FormField";
import { ModalFormActions } from "../components/ModalFormActions";
import { Skeleton } from "../components/Skeleton";
import { ValidatedForm } from "../components/ValidatedForm";
import { qualityIssueTypes } from "../config/quality";
import { useFormSubmit } from "../hooks/useFormSubmit";
import { translate } from "../translations";

/** Report a delivered item (damaged, spoiled, short, wrong); shown inside a modal. */
export function QualityIssueForm({ orderId, onSaved, onCancel }) {
  const [items, setItems] = useState([]),
    [loading, setLoading] = useState(true),
    [itemId, setItemId] = useState(""),
    [issueType, setIssueType] = useState("1"),
    [quantity, setQuantity] = useState("1"),
    [message, setMessage] = useState(""),
    [file, setFile] = useState(null),
    [loadError, setLoadError] = useState("");
  const saved = useRef(null);
  const action = useFormSubmit();
  const item = items.find((entry) => entry.id === itemId);

  useEffect(() => {
    let active = true;
    qualityApi
      .order(orderId)
      .then(({ data }) => {
        if (active)
          setItems(
            data.shopOrders
              .filter((shipment) => shipment.status === 5)
              .flatMap((shipment) => shipment.items.map((entry) => ({ ...entry, shopOrderId: shipment.id }))),
          );
      })
      .catch((exception) => active && setLoadError(exception.message))
      .finally(() => active && setLoading(false));
    return () => {
      active = false;
    };
  }, [orderId]);

  const submit = () =>
    action.submit(async () => {
      if (!item) return;
      try {
        if (file && (file.size > 5 * 1024 * 1024 || !["image/jpeg", "image/png", "application/pdf"].includes(file.type)))
          throw new Error(translate("acct.quality.fileInvalid"));
        if (!saved.current) {
          const result = await qualityApi.create(orderId, {
            shopOrderId: item.shopOrderId,
            orderItemId: item.id,
            issueType: Number(issueType),
            affectedQuantity: Number(quantity),
            subject: translate("acct.quality.subject", { name: item.productName }),
            message: message.trim(),
          });
          saved.current = { caseId: result.data.case.id, messageId: result.data.messages[0]?.id };
        }
        if (file) await qualityApi.attach(saved.current.caseId, saved.current.messageId, file);
      } catch (exception) {
        throw new Error((saved.current ? translate("acct.quality.savedRetry") + " " : "") + exception.message);
      }
      await onSaved(saved.current.caseId);
    });

  if (loading) return <Skeleton height={160} />;
  return (
    <ValidatedForm
      errors={action.fieldErrors}
      onSubmit={(event) => {
        event.preventDefault();
        submit();
      }}
    >
      {loadError && <Alert type="error">{loadError}</Alert>}
      {!items.length && !loadError && <Alert type="info">{translate("acct.quality.none")}</Alert>}
      <fieldset className="dialog-fieldset" disabled={action.busy || Boolean(saved.current)}>
        <FormField label={translate("acct.quality.item")}>
          <Select
            name="orderItemId"
            required
            value={itemId}
            onChange={(event) => {
              setItemId(event.target.value);
              setQuantity(String(Math.min(1, items.find((entry) => entry.id === event.target.value)?.quantity || 1)));
            }}
            options={items.map((entry) => ({ value: entry.id, label: `${entry.productName} · ${entry.quantity} ${entry.unitName}` }))}
          />
        </FormField>
        <div className="form-grid">
          <FormField label={translate("acct.quality.issue")}>
            <Select
              name="issueType"
              required
              value={issueType}
              onChange={(event) => setIssueType(event.target.value)}
              options={qualityIssueTypes.map((value) => ({ value: String(value), label: translate("acct.quality.type." + value) }))}
            />
          </FormField>
          <FormField label={translate("acct.quality.quantity")}>
            <TextInput name="affectedQuantity" required type="number" inputMode="decimal" min="0.001" step="0.001" max={item?.quantity} value={quantity} onChange={(event) => setQuantity(event.target.value)} />
          </FormField>
        </div>
        <FormField label={translate("acct.quality.what")}>
          <TextArea name="message" required minLength={5} maxLength={2000} value={message} onChange={(event) => setMessage(event.target.value)} />
        </FormField>
      </fieldset>
      <FormField label={translate("acct.quality.evidence")} hint={translate("acct.quality.evidenceHint")}>
        <input className="input" name="evidence" type="file" disabled={action.busy} accept="image/jpeg,image/png,application/pdf" onChange={(event) => setFile(event.target.files?.[0] || null)} />
      </FormField>
      <ModalFormActions
        busy={action.busy}
        busyLabel={translate("acct.request.submitting")}
        label={translate(saved.current ? "acct.quality.finish" : "acct.quality.submit")}
        error={action.error}
        disabled={!item}
        onCancel={() => {
          if (saved.current) onSaved(saved.current.caseId);
          else onCancel();
        }}
      />
    </ValidatedForm>
  );
}
