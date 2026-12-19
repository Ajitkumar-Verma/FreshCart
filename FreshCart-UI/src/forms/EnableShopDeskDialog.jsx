import { useState } from "react";
import { adminApi } from "../api/adminApi";
import { Alert } from "../components/Alert";
import { Button } from "../components/Button";
import { Modal } from "../components/Modal";
import { translate } from "../translations";
import { toast } from "../utils/toast";

export function EnableShopDeskDialog({ user, onEnabled, onClose }) {
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const enable = async () => {
    if (busy) return;
    setBusy(true);
    setError("");
    try {
      await adminApi.enableShopDesk(user.id);
      await onEnabled();
      toast.success(translate("mgmt.users.deskEnabled"));
      onClose();
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <Modal title={translate("mgmt.users.enableDeskTitle")} busy={busy} onClose={onClose} size="sm">
      <p>
        {translate("mgmt.users.enableDeskIntro")} <strong>{user.displayName || user.email}</strong>
      </p>
      <p className="muted">{user.email}</p>
      <p>{translate("mgmt.users.enableDeskKept")}</p>
      <p>{translate("mgmt.users.enableDeskSignIn")}</p>
      {error && <Alert type="error">{error}</Alert>}
      <div className="modal__actions">
        <Button variant="secondary" disabled={busy} onClick={onClose}>
          {translate("mgmt.common.cancel")}
        </Button>
        <Button loading={busy} onClick={enable}>
          {translate("mgmt.users.enableDesk")}
        </Button>
      </div>
    </Modal>
  );
}
