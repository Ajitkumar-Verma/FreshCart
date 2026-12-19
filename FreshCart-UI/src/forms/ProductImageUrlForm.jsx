import { allApi } from "../api/allApi";
import { FormField, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";

export function ProductImageUrlForm({ productId, count, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind } = useFormValues({ imageUrl: "", altText: "" });
  const save = async () => {
    const ok = await action.run(
      () => allApi.images.create(productId, { imageUrl: values.imageUrl, altText: values.altText, sortOrder: count }),
      translate("mgmt.images.urlAdded"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("mgmt.images.url")}>
          <TextInput required type="url" inputMode="url" maxLength={2048} {...bind("imageUrl")} />
        </FormField>
        <FormField label={translate("mgmt.images.alt")} hint={translate("mgmt.images.altHint")}>
          <TextInput maxLength={250} {...bind("altText")} />
        </FormField>
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate("mgmt.images.add")} />
    </ValidatedForm>
  );
}
