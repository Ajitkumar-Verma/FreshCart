import { useState } from "react";
import { httpClient } from "../../apis/httpClient";
import { Button } from "../ui/Button";
import { FormField, TextInput } from "../ui/FormField";
import { money } from "../../utils/format";

export function RevisionBalanceForm({ order, onSaved }) {
  const [receipt, setReceipt] = useState(""),
    [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  const document = order.document;
  if (
    !document?.revisionNumber ||
    !document.payment?.paidAt ||
    document.amountDue <= 0 ||
    order.orderStatus === 6
  )
    return null;
  return (
    <form
      className="form-card"
      onSubmit={async (event) => {
        event.preventDefault();
        if (busy) return;
        setBusy(true);
        setError("");
        try {
          await httpClient.post(
            `/api/orders/${order.id}/revision-balance`,
            { amount: document.amountDue, receiptReference: receipt.trim() },
            { suppressErrorToast: true },
          );
          await onSaved();
        } catch (exception) {
          setError(exception.message);
        } finally {
          setBusy(false);
        }
      }}
    >
      <h2>Record revised balance collected</h2>
      <p>
        Outstanding {money(document.amountDue, order.currencyCode)}. Record this
        only after receiving the funds externally; this action records a
        receipt.
      </p>
      <FormField label="Collection receipt">
        <TextInput
          required
          maxLength={200}
          value={receipt}
          disabled={busy}
          onChange={(event) => setReceipt(event.target.value)}
        />
      </FormField>
      {error && (
        <p role="alert" className="field__error">
          {error}
        </p>
      )}
      <Button disabled={busy || !receipt.trim()}>
        Confirm balance received
      </Button>
    </form>
  );
}
