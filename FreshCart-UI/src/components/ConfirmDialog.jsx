import { useState } from "react";
import { translate } from "../translations";
import { Alert } from "./Alert";
import { Button } from "./Button";
import { Modal } from "./Modal";

export function ConfirmDialog({
  title = translate("confirm.title"),
  message,
  confirmLabel = translate("common.confirm"),
  danger = true,
  onConfirm,
  onClose,
}) {
  const [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  return (
    <Modal title={title} onClose={onClose} busy={busy} size="sm">
      <p className="confirm-message">{message || translate("confirm.message")}</p>
      {error && <Alert type="error">{error}</Alert>}
      <div className="modal__actions">
        <Button variant="secondary" disabled={busy} onClick={onClose}>
          {translate("common.cancel")}
        </Button>
        <Button
          variant={danger ? "danger" : "primary"}
          loading={busy}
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
          {busy ? translate("common.pleaseWait") : confirmLabel}
        </Button>
      </div>
    </Modal>
  );
}
