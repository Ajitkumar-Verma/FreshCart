import { useEffect, useState } from "react";
import { accountApi } from "../apis/accountApi";
import { Button } from "../components/ui/Button";
import { FormField, TextInput } from "../components/ui/FormField";
import { passwordPolicy } from "../constants/commerce";
import { routes } from "../constants/routes";

export function ForgotPasswordPage({ onNavigate }) {
  const [email, setEmail] = useState("");
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  const submit = async (event) => {
    event.preventDefault();
    setBusy(true);
    setError("");
    setMessage("");
    try {
      const result = await accountApi.forgotPassword(email);
      setMessage(result.data.message);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <section className="section narrow auth-section">
      <p className="eyebrow">ACCOUNT RECOVERY</p>
      <h1>Forgot your password?</h1>
      <p className="muted">
        Enter your account email. If it belongs to an active account, we’ll send
        a reset link that lasts 30 minutes.
      </p>
      <form className="form-card" onSubmit={submit}>
        <FormField label="Email">
          <TextInput
            type="email"
            autoComplete="email"
            maxLength={256}
            required
            value={email}
            onChange={(event) => setEmail(event.target.value)}
          />
        </FormField>
        <Button type="submit" disabled={busy}>
          {busy ? "Sending…" : "Send reset link"}
        </Button>
      </form>
      {message && (
        <p className="alert" role="status">
          {message} Check your inbox and spam folder.
        </p>
      )}
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      <button className="text-button" onClick={() => onNavigate(routes.signIn)}>
        Back to sign in
      </button>
    </section>
  );
}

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
    if (password !== confirmation) {
      setError("The passwords do not match.");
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
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <section className="section narrow auth-section">
      <p className="eyebrow">ACCOUNT RECOVERY</p>
      <h1>Choose a new password.</h1>
      {!link.token || !link.email ? (
        <p role="alert">
          This reset link is incomplete. Request a new link to continue.
        </p>
      ) : (
        <>
          <p className="muted">
            Resetting the password for {link.email}. Use a different password
            with 12–128 characters.
          </p>
          <form className="form-card" onSubmit={submit}>
            <FormField label="New password">
              <TextInput
                type="password"
                autoComplete="new-password"
                minLength={passwordPolicy.minimumLength}
                maxLength={passwordPolicy.maximumLength}
                required
                value={password}
                onChange={(event) => setPassword(event.target.value)}
              />
            </FormField>
            <FormField label="Confirm new password">
              <TextInput
                type="password"
                autoComplete="new-password"
                minLength={passwordPolicy.minimumLength}
                maxLength={passwordPolicy.maximumLength}
                required
                value={confirmation}
                onChange={(event) => setConfirmation(event.target.value)}
              />
            </FormField>
            <Button type="submit" disabled={busy}>
              {busy ? "Updating…" : "Reset password"}
            </Button>
          </form>
        </>
      )}
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      <button
        className="text-button"
        onClick={() => onNavigate(routes.forgotPassword)}
      >
        Request another reset link
      </button>
    </section>
  );
}
