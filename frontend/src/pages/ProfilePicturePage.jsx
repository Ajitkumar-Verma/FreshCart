import { useEffect, useState } from "react";
import { profileApi } from "../apis/profileApi";
import { useProfile } from "../hooks/useProfile";
import { profileEvents } from "../features/profileEvents";
import { toast } from "../features/toast";
import { ProfileAvatar } from "../components/account/ProfileAvatar";
import { ProfilePictureCropper } from "../components/account/ProfilePictureCropper";
import {
  AccountPageLayout,
  AccountFormActions,
} from "../components/account/AccountPageLayout";
import { Button } from "../components/ui/Button";
import { FormField } from "../components/ui/FormField";
import { profilePicturePolicy } from "../constants/profilePicture";
import { routes } from "../constants/routes";

export function ProfilePicturePage({ onNavigate, removing = false }) {
  const { profile, loading, error } = useProfile();
  const [source, setSource] = useState(null),
    [file, setFile] = useState(null),
    [preview, setPreview] = useState(null);
  const [busy, setBusy] = useState(false),
    [validation, setValidation] = useState(""),
    [uploadError, setUploadError] = useState(null);
  useEffect(() => {
    if (!file) {
      setPreview(null);
      return;
    }
    const url = URL.createObjectURL(file);
    setPreview(url);
    return () => URL.revokeObjectURL(url);
  }, [file]);
  const choose = (event) => {
    const selected = event.target.files?.[0];
    event.target.value = "";
    setValidation("");
    setUploadError(null);
    if (!selected) return;
    if (
      !profilePicturePolicy.acceptedTypes.includes(selected.type) ||
      !selected.size ||
      selected.size > profilePicturePolicy.sourceMaximumBytes
    ) {
      setValidation("Choose a JPEG or PNG picture up to 10 MB to crop.");
      return;
    }
    setFile(null);
    setSource(selected);
  };
  const save = async (event) => {
    event.preventDefault();
    if (busy) return;
    if (!removing && (!file || source))
      return setValidation(
        "Choose your photo area and click Use this crop before saving.",
      );
    setBusy(true);
    setValidation("");
    setUploadError(null);
    try {
      if (removing) await profileApi.removePicture();
      else await profileApi.uploadPicture(file);
      profileEvents.changed();
      toast.success(
        removing ? "Profile picture removed." : "Profile picture saved.",
      );
      onNavigate(routes.profile);
    } catch (exception) {
      setUploadError({
        message:
          exception.status >= 500
            ? "Your picture could not be saved. Try again; if it continues, contact support with the reference below."
            : !exception.status
              ? "Unable to reach FreshCart. Please try again."
              : exception.message,
        reference: exception.traceId,
      });
    } finally {
      setBusy(false);
    }
  };
  return (
    <AccountPageLayout
      title={removing ? "Remove profile picture" : "Profile picture"}
      onNavigate={onNavigate}
    >
      {loading ? (
        <p role="status">Loading profile…</p>
      ) : error ? (
        <p role="alert">{error}</p>
      ) : (
        <form className="form-card" onSubmit={save}>
          <fieldset className="dialog-fieldset" disabled={busy}>
            <div className="profile-picture-preview">
              <ProfileAvatar profile={profile} preview={preview} />
              <div>
                <h2>{profile.displayName}</h2>
                <p className="muted">
                  {removing
                    ? "Your initials will appear in place of your photo."
                    : "Choose exactly how your photo appears in your profile and account header."}
                </p>
              </div>
            </div>
            {removing ? (
              <p>Remove your current profile picture?</p>
            ) : (
              <>
                <FormField
                  label="Choose a profile picture"
                  hint="JPEG or PNG, up to 10 MB to crop. The saved photo is resized to 512 × 512 pixels."
                >
                  <input
                    className="profile-file-input"
                    type="file"
                    accept="image/jpeg,image/png"
                    onChange={choose}
                  />
                </FormField>
                {source && (
                  <ProfilePictureCropper
                    file={source}
                    onComplete={(cropped) => {
                      setFile(cropped);
                      setSource(null);
                      setValidation("");
                    }}
                    onCancel={() => setSource(null)}
                  />
                )}
                {file && !source && (
                  <div className="profile-crop-ready">
                    <p role="status">
                      Crop ready: 512 × 512 pixels ·{" "}
                      {Math.ceil(file.size / 1024)} KB
                    </p>
                    <p className="muted">
                      Review the round preview above, then save your picture.
                    </p>
                  </div>
                )}
              </>
            )}
            {validation && (
              <p role="alert" className="field__error">
                {validation}
              </p>
            )}
            {uploadError && (
              <div className="profile-upload-error" role="alert">
                <p>{uploadError.message}</p>
                {uploadError.reference && (
                  <small>Support reference: {uploadError.reference}</small>
                )}
              </div>
            )}
            <AccountFormActions
              busy={busy}
              submitDisabled={!removing && (!file || Boolean(source))}
              label={removing ? "Remove picture" : "Save picture"}
              onCancel={() => onNavigate(routes.profile)}
            />
            {!removing && profile.hasProfilePicture && (
              <Button
                type="button"
                variant="secondary"
                onClick={() => onNavigate(routes.profilePictureRemove)}
              >
                Remove picture
              </Button>
            )}
          </fieldset>
        </form>
      )}
    </AccountPageLayout>
  );
}
