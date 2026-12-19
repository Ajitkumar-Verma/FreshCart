import { allApi } from "../api/allApi";
import { Checkbox, FormField, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";

export function BranchEditorForm({ shopId, item, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind, bindCheck } = useFormValues({
    name: item?.name || "",
    addressLine: item?.addressLine || "",
    city: item?.city || "",
    postalCode: item?.postalCode || "",
    latitude: item?.latitude ?? "",
    longitude: item?.longitude ?? "",
    isActive: item?.isActive ?? true,
  });
  const save = async () => {
    const body = {
      ...values,
      latitude: values.latitude === "" ? null : Number(values.latitude),
      longitude: values.longitude === "" ? null : Number(values.longitude),
    };
    const ok = await action.run(
      () => (item ? allApi.branches.update(shopId, item.id, body) : allApi.branches.create(shopId, body)),
      translate(item ? "mgmt.branches.updated" : "mgmt.branches.created"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <div className="form-grid">
          <FormField label={translate("mgmt.branches.name")}>
            <TextInput required maxLength={160} {...bind("name")} />
          </FormField>
          <FormField label={translate("mgmt.branches.city")}>
            <TextInput required maxLength={100} autoComplete="address-level2" {...bind("city")} />
          </FormField>
          <FormField label={translate("mgmt.branches.address")}>
            <TextInput required maxLength={300} autoComplete="street-address" {...bind("addressLine")} />
          </FormField>
          <FormField label={translate("mgmt.branches.postalCode")}>
            <TextInput required maxLength={20} autoComplete="postal-code" {...bind("postalCode")} />
          </FormField>
          <FormField label={translate("mgmt.branches.latitude")}>
            <TextInput type="number" inputMode="decimal" step="any" min="-90" max="90" {...bind("latitude")} />
          </FormField>
          <FormField label={translate("mgmt.branches.longitude")}>
            <TextInput type="number" inputMode="decimal" step="any" min="-180" max="180" {...bind("longitude")} />
          </FormField>
        </div>
        <Checkbox label={translate("mgmt.branches.active")} {...bindCheck("isActive")} />
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate(item ? "mgmt.branches.save" : "mgmt.branches.create")} />
    </ValidatedForm>
  );
}
