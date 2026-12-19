import { adminApi } from "../api/adminApi";
import { Modal } from "../components/Modal";
import { ModalFormActions } from "../components/ModalFormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormSubmit } from "../hooks/useFormSubmit";
import { translate } from "../translations";
import { toast } from "../utils/toast";

/** Confirms and saves "enable the shop desk" for one user; the API's message shows inside the form. */
export function EnableShopDeskDialog({ user, onEnabled, onClose }) {
  const action = useFormSubmit();
  const enable = () =>
    action.submit(async () => {
      await adminApi.enableShopDesk(user.id);
      await onEnabled();
      toast.success(translate("mgmt.users.deskEnabled"));
      onClose();
    });
  return (
    <Modal title={translate("mgmt.users.enableDeskTitle")} busy={action.busy} onClose={onClose} size="sm">
      <ValidatedForm
        errors={action.fieldErrors}
        onSubmit={(event) => {
          event.preventDefault();
          enable();
        }}
      >
        <p>
          {translate("mgmt.users.enableDeskIntro")} <strong>{user.displayName || user.email}</strong>
        </p>
        <p className="muted">{user.email}</p>
        <p>{translate("mgmt.users.enableDeskKept")}</p>
        <p>{translate("mgmt.users.enableDeskSignIn")}</p>
        <ModalFormActions
          busy={action.busy}
          label={translate("mgmt.users.enableDesk")}
          error={action.error}
          onCancel={onClose}
        />
      </ValidatedForm>
    </Modal>
  );
}
