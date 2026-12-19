import { useState } from "react";
import { httpClient } from "../api/httpClient";
import { Button } from "../components/Button";
import { FormField, TextInput } from "../components/FormField";
import { Modal } from "../components/Modal";
import { ModalFormActions } from "../components/ModalFormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormSubmit } from "../hooks/useFormSubmit";
import { translate } from "../translations";
import { money } from "../utils/format";
import { toast } from "../utils/toast";

/** Admin action: record that the balance of a revised invoice was collected outside the app. */
export function RevisionBalanceForm({ order, onSaved }) {
  const [receipt, setReceipt] = useState(""),
    [open, setOpen] = useState(false);
  const action = useFormSubmit();
  const document = order.document;
  if (!document?.revisionNumber || !document.payment?.paidAt || document.amountDue <= 0 || order.orderStatus === 6) return null;
  const close = () => {
    if (!action.busy) setOpen(false);
  };
  return (
    <div className="card ord-callout">
      <div>
        <h2>{translate("acct.balance.title")}</h2>
        <p className="muted">{translate("acct.balance.outstanding", { amount: money(document.amountDue, order.currencyCode) })}</p>
      </div>
      <Button onClick={() => setOpen(true)}>{translate("acct.balance.open")}</Button>
      {open && (
        <Modal title={translate("acct.balance.title")} size="sm" busy={action.busy} onClose={close}>
          <ValidatedForm
            errors={action.fieldErrors}
            onSubmit={(event) => {
              event.preventDefault();
              action.submit(async () => {
                await httpClient.post(
                  `/api/orders/${order.id}/revision-balance`,
                  { amount: document.amountDue, receiptReference: receipt.trim() },
                  { suppressErrorToast: true },
                );
                await onSaved();
                toast.success(translate("acct.balance.saved"));
                setOpen(false);
              });
            }}
          >
            <p className="muted">{translate("acct.balance.help", { amount: money(document.amountDue, order.currencyCode) })}</p>
            <fieldset className="dialog-fieldset" disabled={action.busy}>
              <FormField label={translate("acct.balance.receipt")}>
                <TextInput name="receiptReference" required maxLength={200} value={receipt} onChange={(event) => setReceipt(event.target.value)} />
              </FormField>
            </fieldset>
            <ModalFormActions busy={action.busy} busyLabel={translate("acct.saving")} label={translate("acct.balance.confirm")} error={action.error} disabled={!receipt.trim()} onCancel={close} />
          </ValidatedForm>
        </Modal>
      )}
    </div>
  );
}
