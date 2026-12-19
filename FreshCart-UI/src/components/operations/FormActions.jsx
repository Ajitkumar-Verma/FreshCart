import { translate } from "../../translations";
import { Alert } from "../Alert";
import { Button } from "../Button";

/** Failure message (above the buttons) plus the Cancel and submit buttons that end a modal form. */
export function FormActions({ busy = false, error = "", submitLabel = translate("mgmt.common.save"), onCancel, disabled = false }) {
  return (
    <>
      {error && <Alert type="error">{error}</Alert>}
      <div className="modal__actions">
        {onCancel && (
          <Button variant="secondary" disabled={busy} onClick={onCancel}>
            {translate("mgmt.common.cancel")}
          </Button>
        )}
        <Button type="submit" loading={busy} disabled={disabled}>
          {busy ? translate("common.pleaseWait") : submitLabel}
        </Button>
      </div>
    </>
  );
}
