import { useState } from "react";
import { freshcartApi } from "../apis/freshcartApi";
import { Button } from "../components/ui/Button";
import { FormField, TextInput } from "../components/ui/FormField";
import { passwordPolicy } from "../constants/commerce";
import { routes } from "../constants/routes";

export function AuthPage({ onAuthenticated, onNavigate, message = "" }) {
  const [registering, setRegistering] = useState(false);
  const [form, setForm] = useState({
    email: "",
    password: "",
    displayName: "",
    phoneNumber: "",
  });
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  const change = (key, value) =>
    setForm((current) => ({ ...current, [key]: value }));
  const submit = async (event) => {
    event.preventDefault();
    if (busy) return;
    setBusy(true);
    setError("");
    try {
      const result = registering
        ? await freshcartApi.register(form)
        : await freshcartApi.login({
            email: form.email,
            password: form.password,
          });
      await onAuthenticated(result.data);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <section className="section narrow auth-section">
      <p className="eyebrow">WELCOME TO FRESHCART</p>
      <h1>{registering ? "Create your account." : "Welcome back."}</h1>
      {message && (
        <p className="alert" role="status">
          {message}
        </p>
      )}
      <form className="form-card" onSubmit={submit}>
        {registering && (
          <FormField label="Display name">
            <TextInput
              required
              maxLength={160}
              autoComplete="name"
              value={form.displayName}
              onChange={(event) => change("displayName", event.target.value)}
            />
          </FormField>
        )}
        <FormField label="Email">
          <TextInput
            type="email"
            required
            maxLength={256}
            autoComplete="username"
            value={form.email}
            onChange={(event) => change("email", event.target.value)}
          />
        </FormField>
        <FormField
          label="Password"
          hint={registering ? "Use 12–128 characters." : undefined}
        >
          <TextInput
            type="password"
            required
            minLength={registering ? passwordPolicy.minimumLength : undefined}
            maxLength={passwordPolicy.maximumLength}
            autoComplete={registering ? "new-password" : "current-password"}
            value={form.password}
            onChange={(event) => change("password", event.target.value)}
          />
        </FormField>
        {registering && (
          <FormField label="Phone">
            <TextInput
              maxLength={30}
              autoComplete="tel"
              value={form.phoneNumber}
              onChange={(event) => change("phoneNumber", event.target.value)}
            />
          </FormField>
        )}
        {error && (
          <p className="field__error" role="alert">
            {error}
          </p>
        )}
        <Button type="submit" disabled={busy}>
          {busy ? "Please wait…" : registering ? "Create account" : "Sign in"}
        </Button>
      </form>
      {!registering && (
        <button
          className="text-button"
          onClick={() => onNavigate(routes.forgotPassword)}
        >
          Forgot password?
        </button>
      )}
      <button
        className="text-button"
        onClick={() => {
          setRegistering(!registering);
          setError("");
          change("password", "");
        }}
      >
        {registering
          ? "Already have an account? Sign in"
          : "New here? Create an account"}
      </button>
      <button
        className="text-button"
        onClick={() => onNavigate(routes.products)}
      >
        Continue browsing
      </button>
    </section>
  );
}
