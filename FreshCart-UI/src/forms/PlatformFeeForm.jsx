import { allApi } from "../api/allApi";
import { FormField, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";

export function PlatformFeeForm({ shop, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind } = useFormValues({ platformFeePercent: shop.platformFeePercent || 0 });
  const save = async () => {
    const ok = await action.run(
      () => allApi.shops.platformFee(shop.id, Number(values.platformFeePercent)),
      translate("mgmt.shops.feeSaved"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("mgmt.shops.feeLabel", { name: shop.name })}>
          <TextInput required type="number" inputMode="decimal" min="0" max="100" step="0.01" {...bind("platformFeePercent")} />
        </FormField>
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate("mgmt.shops.saveFee")} />
    </ValidatedForm>
  );
}
