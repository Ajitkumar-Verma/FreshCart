import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { FormField, TextInput } from "../components/ui/FormField";

export function InventoryThreshold({ shopId, item, onSaved }) {
  const [value, setValue] = useState(String(item.reorderLevel || 0));
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  useEffect(() => {
    setValue(String(item.reorderLevel || 0));
  }, [item.reorderLevel]);
  return (
    <form
      className="form-card"
      onSubmit={async (event) => {
        event.preventDefault();
        if (busy) return;
        setBusy(true);
        setError("");
        try {
          await allApi.inventory.reorderLevel(shopId, item.id, {
            reorderLevel: Number(value),
          });
          await onSaved();
        } catch (exception) {
          setError(exception.message);
        } finally {
          setBusy(false);
        }
      }}
    >
      <FormField label="Low-stock threshold">
        <TextInput
          required
          disabled={busy}
          type="number"
          min="0"
          max="999999999"
          step="0.001"
          value={value}
          onChange={(event) => setValue(event.target.value)}
        />
      </FormField>
      <Button variant="secondary" disabled={busy} type="submit">
        Save threshold
      </Button>
      {Number(item.quantityOnHand) <= Number(item.reorderLevel) && (
        <p className="field__error" role="status">
          Low-stock alert: this branch is at or below its threshold.
        </p>
      )}
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
    </form>
  );
}
