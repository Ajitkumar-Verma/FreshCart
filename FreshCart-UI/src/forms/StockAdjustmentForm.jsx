import { allApi } from "../api/allApi";
import { FormField, TextArea, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";

export function StockAdjustmentForm({ shopId, item, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind } = useFormValues({ quantity: "", reason: "", notes: "" });
  const save = async () => {
    const ok = await action.run(
      () =>
        allApi.inventory.adjust(shopId, item.id, {
          quantity: Number(values.quantity),
          reason: values.reason || translate("mgmt.inventory.manualAdjustment"),
          notes: values.notes || null,
        }),
      translate("mgmt.inventory.adjusted"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <p className="muted">{translate("mgmt.inventory.currentStock", { value: item.quantityOnHand ?? item.quantity ?? 0 })}</p>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("mgmt.inventory.adjustQuantity")} hint={translate("mgmt.inventory.adjustHint")}>
          <TextInput required type="number" inputMode="decimal" step="any" {...bind("quantity")} />
        </FormField>
        <FormField label={translate("mgmt.inventory.reason")}>
          <TextInput required maxLength={40} {...bind("reason")} />
        </FormField>
        <FormField label={translate("mgmt.inventory.notes")} hint={translate("mgmt.common.optional")}>
          <TextArea maxLength={500} {...bind("notes")} />
        </FormField>
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate("mgmt.inventory.adjust")} />
    </ValidatedForm>
  );
}
