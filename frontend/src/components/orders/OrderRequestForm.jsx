import { useState } from "react";
import { allApi } from "../../apis/allApi";
import { FormField, TextInput, TextArea } from "../ui/FormField";
import { toast } from "../../features/toast";
export function OrderRequestForm({ orderId, kind, maximum, onSaved }) {
  const [amount, setAmount] = useState(String(maximum || "")),
    [reason, setReason] = useState(""),
    [busy, setBusy] = useState(false);
  return (
    <form
      className="form-card"
      onSubmit={async (event) => {
        event.preventDefault();
        if (busy) return;
        setBusy(true);
        try {
          await (kind === "refund"
            ? allApi.orders.refund(orderId, { amount: Number(amount), reason })
            : allApi.orders.dispute(orderId, { reason }));
          toast.success(
            kind === "refund"
              ? "Refund request submitted."
              : "Dispute submitted.",
          );
          await onSaved?.();
        } catch {
          /* API errors appear in the global toast. */
        } finally {
          setBusy(false);
        }
      }}
    >
      <h3>{kind === "refund" ? "Request a refund" : "Open a dispute"}</h3>
      {kind === "refund" && (
        <FormField label="Amount">
          <TextInput
            type="number"
            required
            min="0.01"
            max={maximum}
            step="0.01"
            value={amount}
            onChange={(event) => setAmount(event.target.value)}
          />
        </FormField>
      )}
      <FormField label="Reason">
        <TextArea
          required
          minLength={kind === "refund" ? 1 : 10}
          maxLength={kind === "refund" ? 500 : 2000}
          value={reason}
          onChange={(event) => setReason(event.target.value)}
        />
      </FormField>
      <button className="button button--primary" disabled={busy}>
        {busy ? "Submitting…" : "Submit request"}
      </button>
    </form>
  );
}
