import { useEffect, useState } from "react";
import { freshcartApi, authStorage } from "../apis/freshcartApi";
import { useProfile } from "../hooks/useProfile";
import { profileEvents } from "../features/profileEvents";
import { toast } from "../features/toast";
import {
  AccountPageLayout,
  AccountFormActions,
} from "../components/account/AccountPageLayout";
import { FormField, TextInput } from "../components/ui/FormField";
import { routes } from "../constants/routes";

export function ProfileEditPage({ onNavigate }) {
  const { profile, loading, error } = useProfile();
  const [form, setForm] = useState(null),
    [busy, setBusy] = useState(false);
  useEffect(() => {
    if (profile)
      setForm({
        displayName: profile.displayName,
        email: profile.email,
        phoneNumber: profile.phoneNumber || "",
      });
  }, [profile]);
  const save = async (event) => {
    event.preventDefault();
    setBusy(true);
    try {
      const result = await freshcartApi.updateProfile(form),
        auth = authStorage.read();
      if (auth)
        authStorage.write({
          ...auth,
          displayName: result.data.displayName,
          email: result.data.email,
        });
      profileEvents.changed();
      toast.success("Profile saved.");
      onNavigate(routes.profile);
    } catch {
      /* The API client shows the error toast; keep the draft available. */
    } finally {
      setBusy(false);
    }
  };
  return (
    <AccountPageLayout title="Edit personal details" onNavigate={onNavigate}>
      {loading || (!form && !error) ? (
        <p role="status">Loading profile…</p>
      ) : error ? (
        <p role="alert">{error}</p>
      ) : (
        <form className="form-card" onSubmit={save}>
          <fieldset className="dialog-fieldset" disabled={busy}>
            <FormField label="Display name">
              <TextInput
                required
                maxLength={160}
                autoComplete="name"
                value={form.displayName}
                onChange={(e) =>
                  setForm({ ...form, displayName: e.target.value })
                }
              />
            </FormField>
            <FormField
              label="Email"
              hint="Changing your email requires verification of the new address."
            >
              <TextInput
                type="email"
                required
                maxLength={256}
                autoComplete="email"
                value={form.email}
                onChange={(e) => setForm({ ...form, email: e.target.value })}
              />
            </FormField>
            <FormField label="Phone">
              <TextInput
                type="tel"
                maxLength={30}
                autoComplete="tel"
                value={form.phoneNumber}
                onChange={(e) =>
                  setForm({ ...form, phoneNumber: e.target.value })
                }
              />
            </FormField>
            <AccountFormActions
              busy={busy}
              label="Save profile"
              onCancel={() => onNavigate(routes.profile)}
            />
          </fieldset>
        </form>
      )}
    </AccountPageLayout>
  );
}
