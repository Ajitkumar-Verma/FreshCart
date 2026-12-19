import { useState } from "react";
import { freshcartApi } from "../../api/freshcartApi";
import { Alert } from "../../components/Alert";
import { AuthShell } from "../../components/auth/AuthShell";
import { Button } from "../../components/Button";
import { FormField, TextInput } from "../../components/FormField";
import { PasswordInput } from "../../components/PasswordInput";
import { ValidatedForm } from "../../components/ValidatedForm";
import { passwordPolicy } from "../../config/commerce";
import { routes } from "../../config/routes";
import { translate } from "../../translations/index.js";

export function AuthPage({ onAuthenticated, onNavigate, message = "" }) {
  const [registering, setRegistering] = useState(false);
  const [form, setForm] = useState({
    email: "",
    password: "",
    displayName: "",
    phoneNumber: "",
  });
  const [error, setError] = useState("");
  const [fieldErrors, setFieldErrors] = useState({});
  const [busy, setBusy] = useState(false);
  const change = (key, value) =>
    setForm((current) => ({ ...current, [key]: value }));
  const switchMode = (next) => {
    if (next === registering) return;
    setRegistering(next);
    setError("");
    setFieldErrors({});
    change("password", "");
  };
  const submit = async (event) => {
    event.preventDefault();
    if (busy) return;
    setBusy(true);
    setError("");
    setFieldErrors({});
    try {
      const result = registering
        ? await freshcartApi.register(form)
        : await freshcartApi.login({
            email: form.email,
            password: form.password,
          });
      await onAuthenticated(result.data);
    } catch (exception) {
      setFieldErrors(exception.fieldErrors || {});
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <AuthShell
      eyebrow={translate("store.auth.eyebrow")}
      title={translate(registering ? "store.auth.createTitle" : "store.auth.signInTitle")}
      subtitle={translate(registering ? "store.auth.createSubtitle" : "store.auth.signInSubtitle")}
      footer={
        <button type="button" className="text-button" onClick={() => onNavigate(routes.products)}>
          {translate("store.auth.continueBrowsing")}
        </button>
      }
    >
      <div className="segmented" role="tablist" aria-label={translate("store.auth.mode")}>
        <button type="button" role="tab" aria-selected={!registering} className={registering ? "" : "is-active"} onClick={() => switchMode(false)}>
          {translate("store.auth.signIn")}
        </button>
        <button type="button" role="tab" aria-selected={registering} className={registering ? "is-active" : ""} onClick={() => switchMode(true)}>
          {translate("store.auth.create")}
        </button>
      </div>
      {message && <Alert type="info">{message}</Alert>}
      <ValidatedForm errors={fieldErrors} onSubmit={submit}>
        {registering && (
          <FormField label={translate("store.auth.displayName")}>
            <TextInput
              name="displayName"
              required
              maxLength={160}
              autoComplete="name"
              value={form.displayName}
              onChange={(event) => change("displayName", event.target.value)}
            />
          </FormField>
        )}
        <FormField label={translate("store.auth.email")}>
          <TextInput
            name="email"
            type="email"
            inputMode="email"
            required
            maxLength={256}
            autoComplete="username"
            value={form.email}
            onChange={(event) => change("email", event.target.value)}
          />
        </FormField>
        <FormField
          label={translate("store.auth.password")}
          hint={registering ? translate("store.auth.passwordHint", { min: passwordPolicy.minimumLength, max: passwordPolicy.maximumLength }) : undefined}
        >
          <PasswordInput
            name="password"
            required
            minLength={registering ? passwordPolicy.minimumLength : undefined}
            maxLength={passwordPolicy.maximumLength}
            autoComplete={registering ? "new-password" : "current-password"}
            value={form.password}
            onChange={(event) => change("password", event.target.value)}
          />
        </FormField>
        {registering && (
          <FormField label={translate("store.auth.phone")}>
            <TextInput
              name="phoneNumber"
              type="tel"
              inputMode="tel"
              maxLength={30}
              autoComplete="tel"
              value={form.phoneNumber}
              onChange={(event) => change("phoneNumber", event.target.value)}
            />
          </FormField>
        )}
        {!registering && (
          <button type="button" className="text-button auth-shell__forgot" onClick={() => onNavigate(routes.forgotPassword)}>
            {translate("store.auth.forgot")}
          </button>
        )}
        {error && <Alert type="error">{error}</Alert>}
        <Button type="submit" size="large" fullWidth loading={busy}>
          {translate(busy ? "common.pleaseWait" : registering ? "store.auth.create" : "store.auth.signIn")}
        </Button>
      </ValidatedForm>
    </AuthShell>
  );
}
