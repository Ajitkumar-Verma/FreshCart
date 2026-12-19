import { adminApi } from "../api/adminApi";
import { Checkbox, FormField, Select, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { passwordPolicy } from "../config/commerce";
import { accountRoles, roleText } from "../config/managementRoles";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";

export function ManagedUserCreate({ onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind, bindCheck } = useFormValues({
    email: "",
    displayName: "",
    phoneNumber: "",
    password: "",
    roleName: "Customer",
    confirmAdmin: false,
  });
  const admin = values.roleName === "PlatformAdmin";
  const save = async () => {
    const ok = await action.run(async () => {
      if (admin) {
        // This endpoint returns the new account's tokens; do not replace the current administrator's session.
        await adminApi.createAdministrator({
          email: values.email,
          displayName: values.displayName,
          password: values.password,
        });
      } else {
        const { confirmAdmin, ...body } = values;
        await adminApi.createUser(body);
      }
    }, translate("mgmt.users.created"));
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <div className="form-grid">
          <FormField label={translate("mgmt.users.displayName")}>
            <TextInput required autoComplete="off" maxLength={160} {...bind("displayName")} />
          </FormField>
          <FormField label={translate("mgmt.users.email")}>
            <TextInput required type="email" autoComplete="off" maxLength={256} {...bind("email")} />
          </FormField>
          <FormField label={translate("mgmt.users.password")} hint={translate("mgmt.users.passwordHint", passwordPolicy)}>
            <TextInput
              required
              type="password"
              autoComplete="new-password"
              minLength={passwordPolicy.minimumLength}
              maxLength={passwordPolicy.maximumLength}
              {...bind("password")}
            />
          </FormField>
          <FormField label={translate("mgmt.users.role")}>
            <Select
              required
              {...bind("roleName")}
              options={accountRoles.map((role) => ({ value: role, label: roleText(role) }))}
            />
          </FormField>
          <FormField label={translate("mgmt.users.phoneOptional")}>
            <TextInput type="tel" inputMode="tel" maxLength={30} autoComplete="off" {...bind("phoneNumber")} />
          </FormField>
        </div>
        {admin && (
          <FormField name="confirmAdmin" label="">
            <Checkbox required label={translate("mgmt.users.confirmAdmin")} {...bindCheck("confirmAdmin")} />
          </FormField>
        )}
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate("mgmt.users.create")} />
    </ValidatedForm>
  );
}
