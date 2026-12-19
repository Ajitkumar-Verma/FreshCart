import { allApi } from "../api/allApi";
import { FormField, Select } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";

export function StockCreateForm({ shopId, branches, variants, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind } = useFormValues({ branchId: "", variantId: "" });
  const save = async () => {
    const ok = await action.run(
      () => allApi.inventory.create(shopId, values.branchId, values.variantId),
      translate("mgmt.inventory.created"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("mgmt.scope.branch")}>
          <Select
            required
            {...bind("branchId")}
            options={branches.map((branch) => ({ value: branch.id, label: branch.name }))}
            placeholder={translate(branches.length ? "mgmt.scope.chooseBranch" : "mgmt.scope.noBranches")}
          />
        </FormField>
        <FormField label={translate("mgmt.inventory.variant")}>
          <Select
            required
            {...bind("variantId")}
            options={variants.map((variant) => ({
              value: variant.id,
              label: `${variant.productName} · ${variant.sku || variant.SKU} · ${variant.unitQuantity} ${variant.unitName}`,
            }))}
            placeholder={translate(variants.length ? "mgmt.inventory.chooseVariant" : "mgmt.inventory.noVariants")}
          />
        </FormField>
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate("mgmt.inventory.createRow")} />
    </ValidatedForm>
  );
}
