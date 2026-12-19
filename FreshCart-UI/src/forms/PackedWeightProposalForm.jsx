import { useState } from "react";
import { httpClient } from "../api/httpClient";
import { Button } from "../components/Button";
import { FormField, Select, TextArea, TextInput } from "../components/FormField";
import { Modal } from "../components/Modal";
import { ModalFormActions } from "../components/ModalFormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormSubmit } from "../hooks/useFormSubmit";
import { translate } from "../translations";
import { toast } from "../utils/toast";

const weighedUnits = ["kg", "g", "kilogram", "gram", "kilograms", "grams"];

/** Shop action: record the real packed weight of a weighed item; the customer must approve it. */
export function PackedWeightProposalForm({ shipmentId, items, onSaved }) {
  const eligible = items.filter((item) => weighedUnits.includes(item.unitName?.trim().toLowerCase()));
  const [itemId, setItemId] = useState(""),
    [quantity, setQuantity] = useState(""),
    [reason, setReason] = useState(""),
    [open, setOpen] = useState(false);
  const action = useFormSubmit();
  const item = eligible.find((entry) => entry.id === itemId);
  if (!eligible.length) return null;
  const close = () => {
    if (!action.busy) setOpen(false);
  };
  return (
    <div className="no-print">
      <Button variant="secondary" icon="package" onClick={() => setOpen(true)}>
        {translate("acct.weight.open")}
      </Button>
      {open && (
        <Modal title={translate("acct.weight.title")} size="sm" busy={action.busy} onClose={close}>
          <ValidatedForm
            errors={action.fieldErrors}
            onSubmit={(event) => {
              event.preventDefault();
              if (!item) return;
              action.submit(async () => {
                await httpClient.post(
                  `/api/shipments/${shipmentId}/substitutions`,
                  { orderItemId: item.id, productVariantId: item.productVariantId, quantity: Number(quantity), reason: reason.trim() },
                  { suppressErrorToast: true },
                );
                await onSaved();
                toast.success(translate("acct.weight.sent"));
                setOpen(false);
              });
            }}
          >
            <fieldset className="dialog-fieldset" disabled={action.busy}>
              <FormField label={translate("acct.weight.item")}>
                <Select
                  name="orderItemId"
                  required
                  value={itemId}
                  onChange={(event) => {
                    setItemId(event.target.value);
                    setQuantity("");
                  }}
                  options={eligible.map((entry) => ({
                    value: entry.id,
                    label: translate("acct.weight.estimate", { name: entry.productName, quantity: entry.quantity, unit: entry.unitName }),
                  }))}
                />
              </FormField>
              <FormField
                label={translate("acct.weight.quantity") + (item ? ` (${item.unitName})` : "")}
                hint={translate("acct.weight.hint")}
              >
                <TextInput name="quantity" required type="number" inputMode="decimal" min="0.001" max="9999999" step="0.001" value={quantity} onChange={(event) => setQuantity(event.target.value)} />
              </FormField>
              <FormField label={translate("acct.request.reason")}>
                <TextArea name="reason" required maxLength={500} value={reason} onChange={(event) => setReason(event.target.value)} />
              </FormField>
            </fieldset>
            <ModalFormActions busy={action.busy} busyLabel={translate("acct.request.submitting")} label={translate("acct.weight.submit")} error={action.error} disabled={!item || !quantity} onCancel={close} />
          </ValidatedForm>
        </Modal>
      )}
    </div>
  );
}
