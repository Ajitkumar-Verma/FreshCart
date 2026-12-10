import { useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { FormField, TextInput } from "../components/ui/FormField";
import { assetUrl } from "../utils/format";

export function GalleryImageEditor({ image, productId, onChanged }) {
  const [editing, setEditing] = useState(false);
  const [form, setForm] = useState({
    imageUrl: assetUrl(image.imageUrl),
    altText: image.altText || "",
    sortOrder: image.sortOrder || 0,
  });
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  return (
    <div>
      <img src={assetUrl(image.imageUrl)} alt={image.altText || "Product"} />
      <div className="workflow-actions">
        <button
          className="text-button"
          disabled={busy}
          onClick={() => setEditing(!editing)}
        >
          {editing ? "Cancel" : "Edit"}
        </button>
        <button
          className="text-button danger-text"
          disabled={busy}
          onClick={async () => {
            if (!window.confirm("Remove this product image?")) return;
            setBusy(true);
            setError("");
            try {
              await allApi.images.remove(productId, image.id);
              await onChanged();
            } catch (exception) {
              setError(exception.message);
            } finally {
              setBusy(false);
            }
          }}
        >
          Remove
        </button>
      </div>
      {editing && (
        <form
          className="form-card"
          onSubmit={async (event) => {
            event.preventDefault();
            setBusy(true);
            setError("");
            try {
              await allApi.images.update(productId, image.id, {
                ...form,
                sortOrder: Number(form.sortOrder),
              });
              setEditing(false);
              await onChanged();
            } catch (exception) {
              setError(exception.message);
            } finally {
              setBusy(false);
            }
          }}
        >
          <FormField label="Image URL">
            <TextInput
              required
              type="url"
              maxLength={2048}
              value={form.imageUrl}
              onChange={(event) =>
                setForm({ ...form, imageUrl: event.target.value })
              }
            />
          </FormField>
          <FormField label="Alt text">
            <TextInput
              maxLength={250}
              value={form.altText}
              onChange={(event) =>
                setForm({ ...form, altText: event.target.value })
              }
            />
          </FormField>
          <FormField label="Display order">
            <TextInput
              required
              type="number"
              min="0"
              step="1"
              value={form.sortOrder}
              onChange={(event) =>
                setForm({ ...form, sortOrder: event.target.value })
              }
            />
          </FormField>
          <Button disabled={busy} type="submit">
            Save image
          </Button>
        </form>
      )}
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
    </div>
  );
}
