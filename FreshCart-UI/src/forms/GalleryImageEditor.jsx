import { allApi } from "../api/allApi";
import { FormField, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";
import { assetUrl } from "../utils/format";

/** Edit one gallery image (URL, alt text, order) inside a modal. */
export function GalleryImageEditor({ image, productId, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind } = useFormValues({
    imageUrl: assetUrl(image.imageUrl),
    altText: image.altText || "",
    sortOrder: image.sortOrder || 0,
  });
  const save = async () => {
    const ok = await action.run(
      () => allApi.images.update(productId, image.id, { ...values, sortOrder: Number(values.sortOrder) }),
      translate("mgmt.images.updated"),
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
        <FormField label={translate("mgmt.images.order")}>
          <TextInput required type="number" inputMode="numeric" min="0" step="1" {...bind("sortOrder")} />
        </FormField>
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate("mgmt.images.saveImage")} />
    </ValidatedForm>
  );
}
