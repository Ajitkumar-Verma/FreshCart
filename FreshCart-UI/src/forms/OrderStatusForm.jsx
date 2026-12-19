import { useState } from "react";
import { allApi } from "../api/allApi";
import { FormField, Select, TextArea } from "../components/FormField";
import { ModalFormActions } from "../components/ModalFormActions";
import { orderStatusLabel } from "../components/orders/orderStatus";
import { ValidatedForm } from "../components/ValidatedForm";
import { orderTransitions } from "../config/commerce";
import { useFormSubmit } from "../hooks/useFormSubmit";
import { translate } from "../translations";
import { toast } from "../utils/toast";

/**
 * Moves one shop shipment to its next status with an internal note and an optional customer update.
 * `onCancel` is given when the form sits in a modal; otherwise it renders inline with a single button.
 */
export function OrderStatusForm({ shipment, onSaved, disabled = false, onBusy, onCancel }) {
  const [choice, setChoice] = useState(""),
    [note, setNote] = useState(""),
    [customerNote, setCustomerNote] = useState("");
  const action = useFormSubmit();
  const allowed = orderTransitions[shipment.status] || [];
  if (!allowed.length)
    return (
      <p className="muted">{translate(shipment.status === 5 ? "acct.status.delivered" : "acct.status.cancelled")}</p>
    );
  const save = () => {
    if (disabled || !allowed.includes(Number(choice))) return;
    onBusy?.(true);
    return action
      .submit(async () => {
        await allApi.shopOrders.update(shipment.shopId, shipment.id, {
          status: Number(choice),
          note: note.trim() || null,
          customerNote: customerNote.trim() || null,
        });
        setChoice("");
        setNote("");
        setCustomerNote("");
        await onSaved();
        toast.success(translate("acct.status.updated"));
      })
      .finally(() => onBusy?.(false));
  };
  return (
    <ValidatedForm
      errors={action.fieldErrors}
      onSubmit={(event) => {
        event.preventDefault();
        save();
      }}
    >
      <fieldset className="dialog-fieldset" disabled={action.busy || disabled}>
        <FormField label={translate("acct.status.next")}>
          <Select
            name="status"
            required
            value={choice}
            onChange={(event) => setChoice(event.target.value)}
            options={allowed.map((value) => ({ value, label: orderStatusLabel(value) }))}
          />
        </FormField>
        <FormField label={translate("acct.status.note")} hint={translate("acct.status.noteHint")}>
          <TextArea name="note" maxLength={500} value={note} onChange={(event) => setNote(event.target.value)} />
        </FormField>
        <FormField label={translate("acct.status.customerNote")} hint={translate("acct.status.customerNoteHint")}>
          <TextArea name="customerNote" maxLength={300} value={customerNote} onChange={(event) => setCustomerNote(event.target.value)} />
        </FormField>
      </fieldset>
      {onCancel ? (
        <ModalFormActions busy={action.busy} busyLabel={translate("acct.status.updating")} label={translate("acct.status.update")} error={action.error} disabled={disabled || !allowed.includes(Number(choice))} onCancel={onCancel} />
      ) : (
        <>
          {action.error && <p className="field__error" role="alert">{action.error}</p>}
          <button type="submit" className="button button--primary" disabled={action.busy || disabled || !allowed.includes(Number(choice))}>
            {action.busy ? translate("acct.status.updating") : translate("acct.status.update")}
          </button>
        </>
      )}
    </ValidatedForm>
  );
}
