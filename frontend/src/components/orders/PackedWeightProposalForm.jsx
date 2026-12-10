import { useState } from "react";
import { httpClient } from "../../apis/httpClient";
import { Button } from "../ui/Button";
import { Modal } from "../ui/Modal";
import { FormField, TextInput, TextArea, Select } from "../ui/FormField";

export function PackedWeightProposalForm({ shipmentId, items, onSaved }) {
  const eligible = items.filter((item) =>
    ["kg", "g", "kilogram", "gram", "kilograms", "grams"].includes(
      item.unitName?.trim().toLowerCase(),
    ),
  );
  const [itemId, setItemId] = useState(""),
    [quantity, setQuantity] = useState(""),
    [reason, setReason] = useState("");
  const [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  const [open, setOpen] = useState(false);
  const item = eligible.find((entry) => entry.id === itemId);
  if (!eligible.length) return null;
  return (
    <div className="no-print">
      <Button variant="secondary" onClick={() => setOpen(true)}>
        Record actual packed weight
      </Button>
      {open && (
        <Modal
          title="Actual packed weight"
          onClose={() => {
            if (!busy) setOpen(false);
          }}
        >
          <form
            className="form-card"
            onSubmit={async (event) => {
              event.preventDefault();
              if (busy || !item) return;
              setBusy(true);
              setError("");
              try {
                await httpClient.post(
                  `/api/shipments/${shipmentId}/substitutions`,
                  {
                    orderItemId: item.id,
                    productVariantId: item.productVariantId,
                    quantity: Number(quantity),
                    reason: reason.trim(),
                  },
                  { suppressErrorToast: true },
                );
                await onSaved();
                setOpen(false);
              } catch (exception) {
                setError(exception.message);
              } finally {
                setBusy(false);
              }
            }}
          >
            <FormField label="Weighed item">
              <Select
                required
                value={itemId}
                onChange={(event) => {
                  setItemId(event.target.value);
                  setQuantity("");
                }}
                options={eligible.map((entry) => ({
                  value: entry.id,
                  label: `${entry.productName} · estimate ${entry.quantity} ${entry.unitName}`,
                }))}
              />
            </FormField>
            <FormField
              label={`Actual packed quantity${item ? ` (${item.unitName})` : ""}`}
              hint="The customer must approve the actual quantity and total before this adjustment is applied."
            >
              <TextInput
                required
                disabled={busy}
                type="number"
                min="0.001"
                max="9999999"
                step="0.001"
                value={quantity}
                onChange={(event) => setQuantity(event.target.value)}
              />
            </FormField>
            <FormField label="Reason">
              <TextArea
                required
                disabled={busy}
                maxLength={500}
                value={reason}
                onChange={(event) => setReason(event.target.value)}
              />
            </FormField>
            {error && (
              <p className="field__error" role="alert">
                {error}
              </p>
            )}
            <Button disabled={busy || !item || !quantity}>
              Request packed-weight approval
            </Button>
          </form>
        </Modal>
      )}
    </div>
  );
}
