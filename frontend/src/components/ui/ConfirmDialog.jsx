import { useState } from "react";
import { Modal } from "./Modal";
export function ConfirmDialog({
  title = "Delete item?",
  message,
  onConfirm,
  onClose,
}) {
  const [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  return (
    <Modal title={title} onClose={onClose} busy={busy}>
      <p>
        {message ||
          "This item will be removed. Existing order history is retained."}
      </p>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      <div className="modal__actions">
        <button
          className="button button--secondary"
          disabled={busy}
          onClick={onClose}
        >
          Cancel
        </button>
        <button
          className="button button--danger"
          disabled={busy}
          onClick={async () => {
            setBusy(true);
            try {
              await onConfirm();
              onClose();
            } catch (exception) {
              setError(exception.message);
            } finally {
              setBusy(false);
            }
          }}
        >
          {busy ? "Please wait…" : "Confirm"}
        </button>
      </div>
    </Modal>
  );
}
