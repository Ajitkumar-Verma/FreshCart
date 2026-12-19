import { adminApi } from "../api/adminApi";
import { FormField, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";

export function UserEditorForm({ item, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind } = useFormValues({
    displayName: item.displayName || "",
    email: item.email || "",
    phoneNumber: item.phoneNumber || "",
  });
  const save = async () => {
    const ok = await action.run(() => adminApi.updateUser(item.id, values), translate("mgmt.users.updated"));
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("mgmt.users.displayName")}>
          <TextInput required maxLength={160} autoComplete="off" {...bind("displayName")} />
        </FormField>
        <FormField label={translate("mgmt.users.email")}>
          <TextInput required type="email" maxLength={256} autoComplete="off" {...bind("email")} />
        </FormField>
        <FormField label={translate("mgmt.users.phoneOptional")}>
          <TextInput type="tel" inputMode="tel" maxLength={30} autoComplete="off" {...bind("phoneNumber")} />
        </FormField>
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate("mgmt.users.save")} />
    </ValidatedForm>
  );
}
