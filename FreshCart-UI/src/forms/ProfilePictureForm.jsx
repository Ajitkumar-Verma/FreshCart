import { useEffect, useState } from "react";
import { profileApi } from "../api/profileApi";
import { ProfileAvatar } from "../components/account/ProfileAvatar";
import { ProfilePictureCropper } from "../components/account/ProfilePictureCropper";
import { Alert } from "../components/Alert";
import { FormField } from "../components/FormField";
import { ModalFormActions } from "../components/ModalFormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { profilePicturePolicy } from "../config/profilePicture";
import { useFormSubmit } from "../hooks/useFormSubmit";
import { translate } from "../translations";
import { profileEvents } from "../utils/profileEvents";
import { toast } from "../utils/toast";

export function ProfilePictureForm({ profile, onSaved, onCancel }) {
  const [source, setSource] = useState(null),
    [file, setFile] = useState(null),
    [preview, setPreview] = useState(null),
    [validation, setValidation] = useState("");
  const action = useFormSubmit();
  useEffect(() => {
    if (!file) {
      setPreview(null);
      return undefined;
    }
    const url = URL.createObjectURL(file);
    setPreview(url);
    return () => URL.revokeObjectURL(url);
  }, [file]);
  const choose = (event) => {
    const selected = event.target.files?.[0];
    event.target.value = "";
    setValidation("");
    if (!selected) return;
    if (
      !profilePicturePolicy.acceptedTypes.includes(selected.type) ||
      !selected.size ||
      selected.size > profilePicturePolicy.sourceMaximumBytes
    ) {
      setValidation(translate("acct.picture.invalid"));
      return;
    }
    setFile(null);
    setSource(selected);
  };
  const save = () => {
    if (!file || source) return setValidation(translate("acct.picture.cropFirst"));
    return action.submit(async () => {
      try {
        await profileApi.uploadPicture(file);
      } catch (exception) {
        throw new Error(
          exception.status >= 500
            ? translate("acct.picture.failed", { reference: exception.traceId || "-" })
            : !exception.status
              ? translate("acct.picture.offline")
              : exception.message,
        );
      }
      profileEvents.changed();
      toast.success(translate("acct.picture.saved"));
      onSaved();
    });
  };
  return (
    <ValidatedForm
      onSubmit={(event) => {
        event.preventDefault();
        save();
      }}
    >
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <div className="acct-picture-preview">
          <ProfileAvatar profile={profile} preview={preview} large />
          <p className="muted">{translate("acct.picture.intro")}</p>
        </div>
        <FormField label={translate("acct.picture.choose")} hint={translate("acct.picture.hint")}>
          <input className="input" type="file" accept="image/jpeg,image/png" onChange={choose} />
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
          <Alert type="success">
            {translate("acct.picture.ready", { size: Math.ceil(file.size / 1024) })}
          </Alert>
        )}
      </fieldset>
      {validation && <Alert type="error">{validation}</Alert>}
      <ModalFormActions
        busy={action.busy}
        busyLabel={translate("acct.saving")}
        label={translate("acct.picture.save")}
        error={action.error}
        disabled={!file || Boolean(source)}
        onCancel={onCancel}
      />
    </ValidatedForm>
  );
}
