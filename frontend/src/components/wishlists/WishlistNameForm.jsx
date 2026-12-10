import { useState } from "react";
import { FormField, TextInput } from "../ui/FormField";
export function WishlistNameForm({
  initialName = "",
  onSave,
  onCancel,
  submitLabel,
}) {
  const [name, setName] = useState(initialName),
    [busy, setBusy] = useState(false);
  return (
    <form
      className="form-card page-editor"
      onSubmit={async (event) => {
        event.preventDefault();
        if (busy) return;
        setBusy(true);
        try {
          await onSave(name.trim());
        } catch {
          /* API failures use the shared toast. */
        } finally {
          setBusy(false);
        }
      }}
    >
      <fieldset className="dialog-fieldset" disabled={busy}>
        <FormField label="Wishlist name">
          <TextInput
            required
            autoFocus
            maxLength={100}
            value={name}
            placeholder="Weekly groceries"
            onChange={(event) => setName(event.target.value)}
          />
        </FormField>
        <div className="workflow-actions">
          <button className="button button--primary" disabled={!name.trim()}>
            {busy ? "Saving…" : submitLabel}
          </button>
          <button
            type="button"
            className="button button--secondary"
            onClick={onCancel}
          >
            Cancel
          </button>
        </div>
      </fieldset>
    </form>
  );
}
