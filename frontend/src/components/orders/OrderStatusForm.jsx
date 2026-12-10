import { useState } from "react";
import { allApi } from "../../apis/allApi";
import { Button } from "../ui/Button";
import { FormField, Select, TextArea } from "../ui/FormField";
import { orderStates, orderTransitions } from "../../constants/commerce";
import { toast } from "../../features/toast";

export function OrderStatusForm({
  shipment,
  onSaved,
  disabled = false,
  onBusy,
}) {
  const [choice, setChoice] = useState(""),
    [note, setNote] = useState(""),
    [customerNote, setCustomerNote] = useState("");
  const [saving, setSaving] = useState(false),
    [error, setError] = useState("");
  const allowed = orderTransitions[shipment.status] || [];
  if (!allowed.length)
    return (
      <p className="muted">
        {shipment.status === 5
          ? "This shipment is delivered. There are no further status changes."
          : "This shipment is cancelled. There are no further status changes."}
      </p>
    );
  const save = async (event) => {
    event.preventDefault();
    if (saving || disabled || !allowed.includes(Number(choice))) return;
    setSaving(true);
    onBusy?.(true);
    setError("");
    try {
      await allApi.shopOrders.update(shipment.shopId, shipment.id, {
        status: Number(choice),
        note: note.trim() || null,
        customerNote: customerNote.trim() || null,
      });
      setChoice("");
      setNote("");
      setCustomerNote("");
      await onSaved();
      toast.success("Order status updated. The customer has been notified.");
    } catch (exception) {
      setError(exception.message);
    } finally {
      setSaving(false);
      onBusy?.(false);
    }
  };
  return (
    <form className="order-status-form" onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={saving || disabled}>
        <FormField label="Next status">
          <Select
            required
            value={choice}
            onChange={(event) => setChoice(event.target.value)}
            options={allowed.map((value) => ({
              value,
              label: orderStates[value],
            }))}
          />
        </FormField>
        <FormField
          label="Internal note (shop only)"
          hint="Visible to authorized shop staff; never included in customer messages."
        >
          <TextArea
            maxLength={500}
            value={note}
            onChange={(event) => setNote(event.target.value)}
          />
        </FormField>
        <FormField
          label="Update for customer (optional)"
          hint="This message appears in the order timeline and status email."
        >
          <TextArea
            maxLength={300}
            value={customerNote}
            onChange={(event) => setCustomerNote(event.target.value)}
          />
        </FormField>
        {error && (
          <p className="field__error" role="alert">
            {error}
          </p>
        )}
        <Button
          type="submit"
          disabled={saving || disabled || !allowed.includes(Number(choice))}
        >
          {saving ? "Updating…" : "Update status"}
        </Button>
      </fieldset>
    </form>
  );
}
