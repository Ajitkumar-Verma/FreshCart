import { AccountSecurity } from "../features/AccountSecurity";
import { useEffect, useState } from "react";
import { freshcartApi, authStorage } from "../apis/freshcartApi";
import { accountApi } from "../apis/accountApi";
import { Button } from "../components/ui/Button";
import { FormField, TextInput } from "../components/ui/FormField";
import { passwordPolicy } from "../constants/commerce";

export function ProfilePage({ onSignedOut }) {
  const [profile, setProfile] = useState({ displayName: "", phoneNumber: "", email: "" });
  const [savedEmail, setSavedEmail] = useState("");
  const [passwords, setPasswords] = useState({ currentPassword: "", newPassword: "", confirmation: "" });
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");
  const [passwordError, setPasswordError] = useState("");
  const [saving, setSaving] = useState(false);
  const [changing, setChanging] = useState(false);
  useEffect(() => { freshcartApi.getProfile().then((result) => { setProfile(result.data); setSavedEmail(result.data.email); }).catch((exception) => setError(exception.message)); }, []);
  const save = async (event) => {
    event.preventDefault(); setSaving(true); setError(""); setMessage("");
    try {
      const result = await freshcartApi.updateProfile({ displayName: profile.displayName, phoneNumber: profile.phoneNumber, email: profile.email });
      setProfile(result.data); setSavedEmail(result.data.email); authStorage.write({ ...authStorage.read(), displayName: result.data.displayName, email: result.data.email }); setMessage("Profile saved.");
    } catch (exception) { setError(exception.message); }
    finally { setSaving(false); }
  };
  const changePassword = async (event) => {
    event.preventDefault(); setPasswordError("");
    if (passwords.newPassword !== passwords.confirmation) { setPasswordError("The passwords do not match."); return; }
    if (passwords.newPassword === passwords.currentPassword) { setPasswordError("Choose a password different from your current password."); return; }
    setChanging(true);
    try {
      const result = await accountApi.changePassword({ currentPassword: passwords.currentPassword, newPassword: passwords.newPassword });
      setPasswords({ currentPassword: "", newPassword: "", confirmation: "" });
      onSignedOut(result.data.message);
    } catch (exception) { setPasswordError(exception.message); }
    finally { setChanging(false); }
  };
  return <section className="section narrow"><p className="eyebrow">YOUR ACCOUNT</p><h1>Make it yours.</h1>{profile.id && <p className="muted break-word">Account ID: {profile.id}</p>}
    <form className="form-card" onSubmit={save}><FormField label="Email"><TextInput type="email" required maxLength={256} value={profile.email || ""} onChange={(event) => setProfile({ ...profile, email: event.target.value })} /></FormField><FormField label="Display name"><TextInput required maxLength={160} value={profile.displayName || ""} onChange={(event) => setProfile({ ...profile, displayName: event.target.value })} /></FormField><FormField label="Phone"><TextInput maxLength={30} value={profile.phoneNumber || ""} onChange={(event) => setProfile({ ...profile, phoneNumber: event.target.value })} /></FormField><Button type="submit" disabled={saving}>{saving ? "Saving…" : "Save profile"}</Button>{message && <p role="status">{message}</p>}{error && <p className="field__error" role="alert">{error}</p>}</form>
    <AccountSecurity email={savedEmail} />
    <form className="form-card security-card" onSubmit={changePassword}><h2>Change password</h2><p className="muted">Use 12–128 characters. All your sessions will end after the change, and you’ll sign in again.</p>
      {[['currentPassword', 'Current password'], ['newPassword', 'New password'], ['confirmation', 'Confirm new password']].map(([key, label]) => <FormField label={label} key={key}><TextInput type="password" required autoComplete={key === "currentPassword" ? "current-password" : "new-password"} minLength={key === "currentPassword" ? undefined : passwordPolicy.minimumLength} maxLength={passwordPolicy.maximumLength} value={passwords[key]} onChange={(event) => setPasswords({ ...passwords, [key]: event.target.value })} /></FormField>)}
      {passwordError && <p className="field__error" role="alert">{passwordError}</p>}<Button type="submit" disabled={changing}>{changing ? "Updating…" : "Change password"}</Button>
    </form><button className="text-button" onClick={() => onSignedOut()}>Sign out</button>
  </section>;
}
