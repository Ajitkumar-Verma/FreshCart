import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { FormField, TextInput } from "../components/ui/FormField";

export function PlatformFeeForm({ shop, onSaved }) {
  const [fee, setFee] = useState(shop.platformFeePercent || 0);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  useEffect(() => {
    setFee(shop.platformFeePercent || 0);
  }, [shop.platformFeePercent]);
  return (
    <details>
      <summary>Platform fee: {shop.platformFeePercent || 0}%</summary>
      <form
        className="form-card"
        onSubmit={async (event) => {
          event.preventDefault();
          setBusy(true);
          setError("");
          try {
            await allApi.shops.platformFee(shop.id, Number(fee));
            await onSaved();
          } catch (exception) {
            setError(exception.message);
          } finally {
            setBusy(false);
          }
        }}
      >
        <FormField label={`Commission for ${shop.name} (%)`}>
          <TextInput
            required
            type="number"
            min="0"
            max="100"
            step="0.01"
            value={fee}
            onChange={(event) => setFee(event.target.value)}
          />
        </FormField>
        <Button type="submit" disabled={busy}>
          {busy ? "Saving…" : "Save fee"}
        </Button>
        {error && (
          <p className="field__error" role="alert">
            {error}
          </p>
        )}
      </form>
    </details>
  );
}
