import { useState } from "react";
import { allApi } from "../api/allApi";
import { FormField, TextArea, TextInput } from "../components/FormField";
import { ModalFormActions } from "../components/ModalFormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormSubmit } from "../hooks/useFormSubmit";
import { translate } from "../translations";
import { toast } from "../utils/toast";

/** Refund request (amount and reason) or dispute (reason); shown inside a modal. */
export function OrderRequestForm({ orderId, kind, maximum, onSaved, onCancel }) {
  const [amount, setAmount] = useState(String(maximum || "")),
    [reason, setReason] = useState("");
  const action = useFormSubmit();
  const refund = kind === "refund";
  return (
    <ValidatedForm
      errors={action.fieldErrors}
      onSubmit={(event) => {
        event.preventDefault();
        action.submit(async () => {
          await (refund
            ? allApi.orders.refund(orderId, { amount: Number(amount), reason })
            : allApi.orders.dispute(orderId, { reason }));
          toast.success(translate(refund ? "acct.request.refundSent" : "acct.request.disputeSent"));
          await onSaved?.();
        });
      }}
    >
      <p className="muted">{translate(refund ? "acct.request.refundIntro" : "acct.request.disputeIntro")}</p>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        {refund && (
          <FormField label={translate("acct.request.amount")} hint={translate("acct.request.amountHint", { max: maximum })}>
            <TextInput name="amount" type="number" inputMode="decimal" required min="0.01" max={maximum} step="0.01" value={amount} onChange={(event) => setAmount(event.target.value)} />
          </FormField>
        )}
        <FormField label={translate("acct.request.reason")}>
          <TextArea name="reason" required minLength={refund ? 1 : 10} maxLength={refund ? 500 : 2000} value={reason} onChange={(event) => setReason(event.target.value)} />
        </FormField>
      </fieldset>
      <ModalFormActions busy={action.busy} busyLabel={translate("acct.request.submitting")} label={translate("acct.request.submit")} error={action.error} onCancel={onCancel} />
    </ValidatedForm>
  );
}
