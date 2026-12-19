import { allApi } from "../api/allApi";
import { FormField, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";

export function InventoryThreshold({ shopId, item, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind } = useFormValues({ reorderLevel: String(item.reorderLevel || 0) });
  const save = async () => {
    const ok = await action.run(
      () => allApi.inventory.reorderLevel(shopId, item.id, { reorderLevel: Number(values.reorderLevel) }),
      translate("mgmt.inventory.thresholdSaved"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("mgmt.inventory.threshold")}>
          <TextInput required type="number" inputMode="decimal" min="0" max="999999999" step="0.001" {...bind("reorderLevel")} />
        </FormField>
      </fieldset>
      {Number(item.quantityOnHand) <= Number(item.reorderLevel) && (
        <p className="field__error" role="status">{translate("mgmt.inventory.lowAlert")}</p>
      )}
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate("mgmt.inventory.saveThreshold")} />
    </ValidatedForm>
  );
}
