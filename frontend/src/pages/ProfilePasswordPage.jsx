import { useState } from "react";
import { accountApi } from "../apis/accountApi";
import {
  AccountPageLayout,
  AccountFormActions,
} from "../components/account/AccountPageLayout";
import { FormField, TextInput } from "../components/ui/FormField";
import { passwordPolicy } from "../constants/commerce";
import { routes } from "../constants/routes";

export function ProfilePasswordPage({ onNavigate, onSignedOut }) {
  const [form, setForm] = useState({
    currentPassword: "",
    newPassword: "",
    confirmation: "",
  });
  const [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  const save = async (event) => {
    event.preventDefault();
    setError("");
    if (form.newPassword !== form.confirmation)
      return setError("The passwords do not match.");
    if (form.newPassword === form.currentPassword)
      return setError(
        "Choose a password different from your current password.",
      );
    setBusy(true);
    try {
      const result = await accountApi.changePassword({
        currentPassword: form.currentPassword,
        newPassword: form.newPassword,
      });
      onSignedOut(result.data.message);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <AccountPageLayout title="Change password" onNavigate={onNavigate}>
      <form className="form-card" onSubmit={save}>
        <p className="muted">
          Use 12–128 characters. All sessions will end after the change, and
          you’ll sign in again.
        </p>
        <fieldset className="dialog-fieldset" disabled={busy}>
          {[
            ["currentPassword", "Current password"],
            ["newPassword", "New password"],
            ["confirmation", "Confirm new password"],
          ].map(([key, label]) => (
            <FormField key={key} label={label}>
              <TextInput
                type="password"
                required
                autoComplete={
                  key === "currentPassword"
                    ? "current-password"
                    : "new-password"
                }
                minLength={
                  key === "currentPassword"
                    ? undefined
                    : passwordPolicy.minimumLength
                }
                maxLength={passwordPolicy.maximumLength}
                value={form[key]}
                onChange={(e) => setForm({ ...form, [key]: e.target.value })}
              />
            </FormField>
          ))}
          {error && (
            <p className="field__error" role="alert">
              {error}
            </p>
          )}
          <AccountFormActions
            busy={busy}
            label="Change password"
            onCancel={() => onNavigate(routes.profile)}
          />
        </fieldset>
      </form>
    </AccountPageLayout>
  );
}
