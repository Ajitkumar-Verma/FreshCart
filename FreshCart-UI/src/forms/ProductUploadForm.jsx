import { useState } from "react";
import { allApi } from "../api/allApi";
import { FormField, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { translate } from "../translations";

export function ProductUploadForm({ productId, count, onSaved, onCancel }) {
  const action = useFormAction();
  const [file, setFile] = useState(null);
  const [alt, setAlt] = useState("");
  const save = async () => {
    const data = new FormData();
    data.append("file", file);
    data.append("altText", alt);
    data.append("sortOrder", String(count));
    const ok = await action.run(() => allApi.images.upload(productId, data), translate("mgmt.images.uploaded"));
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("mgmt.images.file")} name="file">
          <TextInput type="file" name="file" accept="image/png,image/jpeg,image/gif,image/webp" required onChange={(event) => setFile(event.target.files?.[0] || null)} />
        </FormField>
        <FormField label={translate("mgmt.images.alt")} hint={translate("mgmt.images.altHint")} name="altText">
          <TextInput name="altText" maxLength={250} value={alt} onChange={(event) => setAlt(event.target.value)} />
        </FormField>
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} disabled={!file} submitLabel={translate("mgmt.images.upload")} />
    </ValidatedForm>
  );
}
