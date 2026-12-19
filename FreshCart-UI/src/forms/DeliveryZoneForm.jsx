import { allApi } from "../api/allApi";
import { Checkbox, FormField, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";

export function DeliveryZoneForm({ shopId, branchId, item, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind, bindCheck } = useFormValues({
    name: item?.name || "",
    postalCode: item?.postalCode || "",
    deliveryFee: item?.deliveryFee ?? 0,
    minimumOrder: item?.minimumOrder ?? 0,
    isActive: item?.isActive ?? true,
  });
  const save = async () => {
    const body = { ...values, deliveryFee: Number(values.deliveryFee), minimumOrder: Number(values.minimumOrder) };
    const ok = await action.run(
      () =>
        item
          ? allApi.delivery.updateZone(shopId, branchId, item.id, body)
          : allApi.delivery.createZone(shopId, branchId, body),
      translate(item ? "mgmt.zones.updated" : "mgmt.zones.created"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <div className="form-grid">
          <FormField label={translate("mgmt.zones.name")}>
            <TextInput required maxLength={120} {...bind("name")} />
          </FormField>
          <FormField label={translate("mgmt.zones.postalCode")}>
            <TextInput required maxLength={20} autoComplete="postal-code" {...bind("postalCode")} />
          </FormField>
          <FormField label={translate("mgmt.zones.fee")}>
            <TextInput required type="number" inputMode="decimal" min="0" step="0.01" {...bind("deliveryFee")} />
          </FormField>
          <FormField label={translate("mgmt.zones.minimum")}>
            <TextInput required type="number" inputMode="decimal" min="0" step="0.01" {...bind("minimumOrder")} />
          </FormField>
        </div>
        <Checkbox label={translate("mgmt.zones.active")} {...bindCheck("isActive")} />
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate(item ? "mgmt.zones.save" : "mgmt.zones.create")} />
    </ValidatedForm>
  );
}
