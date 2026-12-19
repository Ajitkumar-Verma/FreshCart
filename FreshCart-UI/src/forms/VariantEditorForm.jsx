import { allApi } from "../api/allApi";
import { Checkbox, FormField, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";
import { initial } from "../pages/management/managementDefaults";

export function VariantEditorForm({ productId, item, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind, bindCheck } = useFormValues(
    item
      ? {
          SKU: item.sku || item.SKU || "",
          unitName: item.unitName,
          unitQuantity: item.unitQuantity,
          unitPrice: item.unitPrice,
          currencyCode: item.currencyCode,
          isDefault: Boolean(item.isDefault),
          isActive: item.isActive ?? true,
        }
      : initial.variant,
  );
  const save = async () => {
    const body = {
      ...values,
      unitQuantity: Number(values.unitQuantity),
      unitPrice: Number(values.unitPrice),
      currencyCode: values.currencyCode.toUpperCase(),
    };
    const ok = await action.run(
      () => (item ? allApi.variants.update(productId, item.id, body) : allApi.variants.create(productId, body)),
      translate(item ? "mgmt.variants.updated" : "mgmt.variants.created"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <div className="form-grid">
          <FormField label={translate("mgmt.variants.sku")}>
            <TextInput required maxLength={60} {...bind("SKU")} />
          </FormField>
          <FormField label={translate("mgmt.variants.unit")}>
            <TextInput required maxLength={30} {...bind("unitName")} />
          </FormField>
          <FormField label={translate("mgmt.variants.quantity")}>
            <TextInput required type="number" inputMode="decimal" min="0.001" step="any" {...bind("unitQuantity")} />
          </FormField>
          <FormField label={translate("mgmt.variants.price")}>
            <TextInput required type="number" inputMode="decimal" min="0" step="0.01" {...bind("unitPrice")} />
          </FormField>
          <FormField label={translate("mgmt.variants.currency")}>
            <TextInput required minLength={3} maxLength={3} {...bind("currencyCode")} />
          </FormField>
        </div>
        <Checkbox label={translate("mgmt.variants.default")} {...bindCheck("isDefault")} />
        <Checkbox label={translate("mgmt.variants.active")} {...bindCheck("isActive")} />
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate(item ? "mgmt.variants.save" : "mgmt.variants.create")} />
    </ValidatedForm>
  );
}
