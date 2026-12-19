import { useState } from "react";
import { accountApi } from "../../api/accountApi";
import { Alert } from "../../components/Alert";
import { AuthShell } from "../../components/auth/AuthShell";
import { Button } from "../../components/Button";
import { FormField, TextInput } from "../../components/FormField";
import { ValidatedForm } from "../../components/ValidatedForm";
import { routes } from "../../config/routes";
import { translate } from "../../translations/index.js";

export function ForgotPasswordPage({ onNavigate }) {
  const [email, setEmail] = useState("");
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");
  const [fieldErrors, setFieldErrors] = useState({});
  const [busy, setBusy] = useState(false);
  const submit = async (event) => {
    event.preventDefault();
    setBusy(true);
    setError("");
    setFieldErrors({});
    setMessage("");
    try {
      const result = await accountApi.forgotPassword(email);
      setMessage(result.data.message);
    } catch (exception) {
      setFieldErrors(exception.fieldErrors || {});
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <AuthShell
      eyebrow={translate("store.recover.eyebrow")}
      title={translate("store.recover.forgotTitle")}
      subtitle={translate("store.recover.forgotSubtitle")}
      footer={
        <button type="button" className="text-button" onClick={() => onNavigate(routes.signIn)}>
          {translate("store.recover.backToSignIn")}
        </button>
      }
    >
      <ValidatedForm errors={fieldErrors} onSubmit={submit}>
        <FormField label={translate("store.auth.email")}>
          <TextInput
            name="email"
            type="email"
            inputMode="email"
            autoComplete="email"
            maxLength={256}
            required
            value={email}
            onChange={(event) => setEmail(event.target.value)}
          />
        </FormField>
        {message && <Alert type="success">{message} {translate("store.recover.checkInbox")}</Alert>}
        {error && <Alert type="error">{error}</Alert>}
        <Button type="submit" size="large" fullWidth loading={busy}>
          {translate(busy ? "store.recover.sending" : "store.recover.send")}
        </Button>
      </ValidatedForm>
    </AuthShell>
  );
}
