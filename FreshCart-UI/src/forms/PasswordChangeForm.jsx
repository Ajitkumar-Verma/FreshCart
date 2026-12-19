import { useState } from "react";
import { accountApi } from "../api/accountApi";
import { FormField, TextInput } from "../components/FormField";
import { ModalFormActions } from "../components/ModalFormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { passwordPolicy } from "../config/commerce";
import { useFormSubmit } from "../hooks/useFormSubmit";
import { translate } from "../translations";

const fields = [
  ["currentPassword", "acct.password.current", "current-password"],
  ["newPassword", "acct.password.new", "new-password"],
  ["confirmation", "acct.password.confirm", "new-password"],
];

export function PasswordChangeForm({ onChanged, onCancel }) {
  const [form, setForm] = useState({ currentPassword: "", newPassword: "", confirmation: "" });
  const [mismatch, setMismatch] = useState({});
  const action = useFormSubmit();
  const save = () => {
    if (form.newPassword !== form.confirmation)
      return setMismatch({ confirmation: translate("acct.password.mismatch") });
    if (form.newPassword === form.currentPassword)
      return setMismatch({ newPassword: translate("acct.password.same") });
    setMismatch({});
    return action.submit(async () => {
      const result = await accountApi.changePassword({
        currentPassword: form.currentPassword,
        newPassword: form.newPassword,
      });
      onChanged(result.data.message);
    });
  };
  return (
    <ValidatedForm
      errors={{ ...action.fieldErrors, ...mismatch }}
      onSubmit={(event) => {
        event.preventDefault();
        save();
      }}
    >
      <p className="muted">
        {translate("acct.password.policy", { min: passwordPolicy.minimumLength, max: passwordPolicy.maximumLength })}
      </p>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        {fields.map(([key, label, autoComplete]) => (
          <FormField key={key} label={translate(label)}>
            <TextInput
              name={key}
              type="password"
              required
              autoComplete={autoComplete}
              minLength={key === "currentPassword" ? undefined : passwordPolicy.minimumLength}
              maxLength={passwordPolicy.maximumLength}
              value={form[key]}
              onChange={(event) => setForm({ ...form, [key]: event.target.value })}
            />
          </FormField>
        ))}
      </fieldset>
      <ModalFormActions busy={action.busy} busyLabel={translate("acct.saving")} label={translate("acct.password.submit")} error={action.error} onCancel={onCancel} />
    </ValidatedForm>
  );
}
