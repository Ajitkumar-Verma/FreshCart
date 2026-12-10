import { useState } from "react";
import { adminApi } from "../apis/adminApi";
import { Button } from "../components/ui/Button";
import { Modal } from "../components/ui/Modal";
import { toast } from "./toast";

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
      toast.success(
        "Shop desk access enabled. Ask the team member to sign out and sign in again.",
      );
      onClose();
    } catch (exception) {
      setError(exception.message);
      toast.error(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <Modal title="Enable shop desk access" busy={busy} onClose={onClose}>
      <p>
        Enable Shop staff application access for{" "}
        <strong>{user.displayName || user.email}</strong>?
      </p>
      <p className="muted">{user.email}</p>
      <p>
        Existing roles are kept. Shop access is still limited by their assigned
        shop memberships and shop role.
      </p>
      <p>
        The team member must sign out and sign in again to load the new access.
      </p>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      <div className="modal__actions">
        <Button variant="secondary" disabled={busy} onClick={onClose}>
          Cancel
        </Button>
        <Button disabled={busy} onClick={enable}>
          {busy ? "Enabling…" : "Enable shop desk"}
        </Button>
      </div>
    </Modal>
  );
}
