import { useState } from "react";
import { adminApi } from "../apis/adminApi";
import { Button } from "../components/ui/Button";
import { FormField, Select, TextInput } from "../components/ui/FormField";
import { passwordPolicy } from "../constants/commerce";

const blank = {
  email: "",
  displayName: "",
  phoneNumber: "",
  password: "",
  roleName: "Customer",
};
export function ManagedUserCreate({ onCreated }) {
  const [form, setForm] = useState(blank);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const submit = async (event) => {
    event.preventDefault();
    setBusy(true);
    setError("");
    setMessage("");
    try {
      if (form.roleName === "PlatformAdmin") {
        if (
          !window.confirm(
            "Create another platform administrator with access to all shops and customer administration?",
          )
        )
          return;
        // This endpoint returns the new account's tokens; do not replace the current administrator's session.
        await adminApi.createAdministrator({
          email: form.email,
          displayName: form.displayName,
          password: form.password,
        });
      } else await adminApi.createUser(form);
      setForm(blank);
      setMessage("Account created.");
      await onCreated();
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <form className="form-card security-card" onSubmit={submit}>
      <h3>Create an account</h3>
      <div className="form-grid">
        <FormField label="Display name">
          <TextInput
            required
            autoComplete="off"
            maxLength={160}
            value={form.displayName}
            onChange={(event) =>
              setForm({ ...form, displayName: event.target.value })
            }
          />
        </FormField>
        <FormField label="Email">
          <TextInput
            required
            type="email"
            autoComplete="off"
            maxLength={256}
            value={form.email}
            onChange={(event) =>
              setForm({ ...form, email: event.target.value })
            }
          />
        </FormField>
        <FormField label="Initial password" hint="12–128 characters">
          <TextInput
            required
            type="password"
            autoComplete="new-password"
            minLength={passwordPolicy.minimumLength}
            maxLength={passwordPolicy.maximumLength}
            value={form.password}
            onChange={(event) =>
              setForm({ ...form, password: event.target.value })
            }
          />
        </FormField>
        <FormField label="Account role">
          <Select
            required
            value={form.roleName}
            onChange={(event) =>
              setForm({ ...form, roleName: event.target.value })
            }
            options={[
              "Customer",
              "ShopOwner",
              "ShopStaff",
              "PlatformAdmin",
            ].map((role) => ({ value: role, label: role }))}
          />
        </FormField>
        <FormField label="Phone (optional)">
          <TextInput
            maxLength={30}
            value={form.phoneNumber}
            onChange={(event) =>
              setForm({ ...form, phoneNumber: event.target.value })
            }
          />
        </FormField>
      </div>
      <Button type="submit" disabled={busy}>
        {busy ? "Creating…" : "Create account"}
      </Button>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {message && <p role="status">{message}</p>}
    </form>
  );
}
