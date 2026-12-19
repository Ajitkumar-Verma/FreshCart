import { useEffect, useState } from "react";
import { accountApi } from "../../api/accountApi";
import { Alert } from "../../components/Alert";
import { AuthShell } from "../../components/auth/AuthShell";
import { Button } from "../../components/Button";
import { FormField } from "../../components/FormField";
import { PasswordInput } from "../../components/PasswordInput";
import { ValidatedForm } from "../../components/ValidatedForm";
import { passwordPolicy } from "../../config/commerce";
import { routes } from "../../config/routes";
import { translate } from "../../translations/index.js";

export function ResetPasswordPage({ onNavigate, onPasswordReset }) {
  const [link] = useState(() => {
    const parameters = new URLSearchParams(window.location.search);
    return {
      email: parameters.get("email") || "",
      token: parameters.get("token") || "",
    };
  });
  const [password, setPassword] = useState("");
  const [confirmation, setConfirmation] = useState("");
  const [error, setError] = useState("");
  const [fieldErrors, setFieldErrors] = useState({});
  const [busy, setBusy] = useState(false);
  useEffect(() => {
    // Keep the secret in component memory and remove it from the address bar/history entry.
    window.history.replaceState(
      { route: routes.resetPassword },
      "",
      `${window.location.pathname}#${routes.resetPassword}`,
    );
  }, []);
  const submit = async (event) => {
    event.preventDefault();
    setError("");
    setFieldErrors({});
    if (password !== confirmation) {
      setFieldErrors({ confirmPassword: translate("store.recover.mismatch") });
      return;
    }
    setBusy(true);
    try {
      const result = await accountApi.resetPassword({
        ...link,
        newPassword: password,
      });
      setPassword("");
      setConfirmation("");
      onPasswordReset(result.data.message);
    } catch (exception) {
      setFieldErrors(exception.fieldErrors || {});
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  const complete = Boolean(link.token && link.email);
  return (
    <AuthShell
      eyebrow={translate("store.recover.eyebrow")}
      title={translate("store.recover.resetTitle")}
      subtitle={complete ? translate("store.recover.resetSubtitle", { email: link.email, min: passwordPolicy.minimumLength, max: passwordPolicy.maximumLength }) : undefined}
      footer={
        <button type="button" className="text-button" onClick={() => onNavigate(routes.forgotPassword)}>
          {translate("store.recover.another")}
        </button>
      }
    >
      {!complete ? (
        <Alert type="error">{translate("store.recover.incomplete")}</Alert>
      ) : (
        <ValidatedForm errors={fieldErrors} onSubmit={submit}>
          <FormField label={translate("store.recover.newPassword")}>
            <PasswordInput
              name="newPassword"
              autoComplete="new-password"
              minLength={passwordPolicy.minimumLength}
              maxLength={passwordPolicy.maximumLength}
              required
              value={password}
              onChange={(event) => setPassword(event.target.value)}
            />
          </FormField>
          <FormField label={translate("store.recover.confirmPassword")}>
            <PasswordInput
              name="confirmPassword"
              autoComplete="new-password"
              minLength={passwordPolicy.minimumLength}
              maxLength={passwordPolicy.maximumLength}
              required
              value={confirmation}
              onChange={(event) => setConfirmation(event.target.value)}
            />
          </FormField>
          {error && <Alert type="error">{error}</Alert>}
          <Button type="submit" size="large" fullWidth loading={busy}>
            {translate(busy ? "store.recover.updating" : "store.recover.reset")}
          </Button>
        </ValidatedForm>
      )}
    </AuthShell>
  );
}
