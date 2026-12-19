import { allApi } from "../api/allApi";
import { FormField, TextArea, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";

export function ShopEditorForm({ item, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind } = useFormValues({
    name: item?.name || "",
    slug: item?.slug || "",
    description: item?.description || "",
  });
  const save = async () => {
    const ok = await action.run(
      () => (item ? allApi.shops.update(item.id, values) : allApi.shops.create(values)),
      translate(item ? "mgmt.shops.updated" : "mgmt.shops.created"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("mgmt.shops.name")}>
          <TextInput required maxLength={160} {...bind("name")} />
        </FormField>
        <FormField label={translate("mgmt.shops.slug")} hint={translate("mgmt.shops.slugHint")}>
          <TextInput
            required
            maxLength={80}
            pattern="[a-z0-9]+(?:-[a-z0-9]+)*"
            title={translate("mgmt.shops.slugHint")}
            {...bind("slug")}
          />
        </FormField>
        <FormField label={translate("mgmt.shops.description")}>
          <TextArea maxLength={1000} {...bind("description")} />
        </FormField>
      </fieldset>
      <FormActions
        busy={action.busy}
        onCancel={onCancel}
        submitLabel={translate(item ? "mgmt.shops.save" : "mgmt.shops.create")}
      />
    </ValidatedForm>
  );
}
