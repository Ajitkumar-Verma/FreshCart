import { translate } from "../translations";
import { Alert } from "./Alert";
import { Button } from "./Button";

/** Error message (above the buttons) and the Cancel / Save buttons that end every modal form. */
export function ModalFormActions({ busy = false, label, busyLabel, error = "", onCancel, disabled = false, danger = false }) {
  return (
    <>
      {error && <Alert type="error">{error}</Alert>}
      <div className="modal__actions">
        <Button variant="secondary" disabled={busy} onClick={onCancel}>
          {translate("common.cancel")}
        </Button>
        <Button type="submit" variant={danger ? "danger" : "primary"} loading={busy} disabled={disabled}>
          {busy ? busyLabel || translate("common.pleaseWait") : label}
        </Button>
      </div>
    </>
  );
}
