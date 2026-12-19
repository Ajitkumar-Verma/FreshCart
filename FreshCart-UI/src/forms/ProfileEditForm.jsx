import { useState } from "react";
import { freshcartApi, authStorage } from "../api/freshcartApi";
import { FormField, TextInput } from "../components/FormField";
import { ModalFormActions } from "../components/ModalFormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormSubmit } from "../hooks/useFormSubmit";
import { translate } from "../translations";
import { profileEvents } from "../utils/profileEvents";
import { toast } from "../utils/toast";

export function ProfileEditForm({ profile, onSaved, onCancel }) {
  const [form, setForm] = useState({
    displayName: profile.displayName || "",
    email: profile.email || "",
    phoneNumber: profile.phoneNumber || "",
  });
  const action = useFormSubmit();
  const change = (key) => (event) => setForm({ ...form, [key]: event.target.value });
  const save = () =>
    action.submit(async () => {
      const result = await freshcartApi.updateProfile(form),
        auth = authStorage.read();
      if (auth)
        authStorage.write({ ...auth, displayName: result.data.displayName, email: result.data.email });
      profileEvents.changed();
      toast.success(translate("acct.profile.saved"));
      onSaved();
    });
  return (
    <ValidatedForm
      errors={action.fieldErrors}
      onSubmit={(event) => {
        event.preventDefault();
        save();
      }}
    >
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("acct.profile.name")}>
          <TextInput name="displayName" required maxLength={160} autoComplete="name" value={form.displayName} onChange={change("displayName")} />
        </FormField>
        <FormField label={translate("acct.profile.email")} hint={translate("acct.profile.emailHint")}>
          <TextInput name="email" type="email" inputMode="email" required maxLength={256} autoComplete="email" value={form.email} onChange={change("email")} />
        </FormField>
        <FormField label={translate("acct.profile.phone")}>
          <TextInput name="phoneNumber" type="tel" inputMode="tel" maxLength={30} autoComplete="tel" value={form.phoneNumber} onChange={change("phoneNumber")} />
        </FormField>
      </fieldset>
      <ModalFormActions busy={action.busy} busyLabel={translate("acct.saving")} label={translate("acct.profile.save")} error={action.error} onCancel={onCancel} />
    </ValidatedForm>
  );
}
