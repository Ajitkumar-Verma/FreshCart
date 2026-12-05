import { useEffect, useState } from "react";
import { profileApi } from "../apis/profileApi";
import { useProfile } from "../hooks/useProfile";
import { profileEvents } from "../features/profileEvents";
import { toast } from "../features/toast";
import { ProfileAvatar } from "../components/account/ProfileAvatar";
import { AccountPageLayout, AccountFormActions } from "../components/account/AccountPageLayout";
import { Button } from "../components/ui/Button";
import { FormField } from "../components/ui/FormField";
import { routes } from "../constants/routes";

export function ProfilePicturePage({ onNavigate, removing = false }) {
  const { profile, loading, error } = useProfile();
  const [file, setFile] = useState(null), [preview, setPreview] = useState(null);
  const [busy, setBusy] = useState(false), [validation, setValidation] = useState("");
  useEffect(() => { if (!file) { setPreview(null); return; } const url = URL.createObjectURL(file); setPreview(url); return () => URL.revokeObjectURL(url); }, [file]);
  const choose = (event) => {
    const selected = event.target.files?.[0]; setValidation(""); setFile(null);
    if (!selected) return;
    if (!["image/jpeg", "image/png"].includes(selected.type) || !selected.size || selected.size > 2 * 1024 * 1024) { setValidation("Choose a JPEG or PNG picture up to 2 MB."); event.target.value = ""; return; }
    setFile(selected);
  };
  const save = async (event) => {
    event.preventDefault();
    if (!removing && !file) return setValidation("Choose a picture first.");
    setBusy(true);
    try { if (removing) await profileApi.removePicture(); else await profileApi.uploadPicture(file); profileEvents.changed(); toast.success(removing ? "Profile picture removed." : "Profile picture saved."); onNavigate(routes.profile); }
    catch { /* Keep the selected file available after the API error toast. */ }
    finally { setBusy(false); }
  };
  return <AccountPageLayout title={removing ? "Remove profile picture" : "Profile picture"} onNavigate={onNavigate}>
    {loading ? <p role="status">Loading profile…</p> : error ? <p role="alert">{error}</p> : <form className="form-card" onSubmit={save}><fieldset className="dialog-fieldset" disabled={busy}>
      <div className="profile-picture-preview"><ProfileAvatar profile={profile} preview={preview} /><div><h2>{profile.displayName}</h2><p className="muted">{removing ? "Your initials will appear in place of your photo." : "Your photo appears in your profile and account header."}</p></div></div>
      {removing ? <p>Remove your current profile picture?</p> : <><FormField label="Choose a profile picture" hint="JPEG or PNG, up to 2 MB. Choose a clear, square photo for the best result."><input className="profile-file-input" type="file" accept="image/jpeg,image/png" onChange={choose} /></FormField>{file && <p role="status">Ready to save: {file.name}</p>}</>}
      {validation && <p role="alert" className="field__error">{validation}</p>}<AccountFormActions busy={busy} label={removing ? "Remove picture" : "Save picture"} onCancel={() => onNavigate(routes.profile)} />
      {!removing && profile.hasProfilePicture && <Button type="button" variant="secondary" onClick={() => onNavigate(routes.profilePictureRemove)}>Remove picture</Button>}
    </fieldset></form>}
  </AccountPageLayout>;
}
