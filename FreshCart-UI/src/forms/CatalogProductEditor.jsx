import { useState } from "react";
import { allApi } from "../api/allApi";
import { Button } from "../components/Button";
import { ConfirmDialog } from "../components/ConfirmDialog";
import { Checkbox, DatePicker, FormField, Select, TextArea, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";
import { toast } from "../utils/toast";
import { localDate } from "../utils/format";

export function CatalogProductEditor({ product, categories, onSaved, onDeleted }) {
  const action = useFormAction();
  const [confirming, setConfirming] = useState(false);
  const productId = product.productId || product.id;
  const { values, bind, bindCheck } = useFormValues({
    name: product.name,
    description: product.description || "",
    origin: product.origin || "",
    season: product.season || "",
    grade: product.grade || "",
    packedOn: product.packedOn ? String(product.packedOn).slice(0, 10) : "",
    storageInstructions: product.storageInstructions || "",
    certificationName: product.certificationName || "",
    certificationReference: product.certificationReference || "",
    categoryId: product.categoryId,
    isActive: product.isActive ?? true,
  });
  const save = async () => {
    let updated;
    const ok = await action.run(async () => {
      updated = await allApi.products.update(productId, { ...values, packedOn: values.packedOn || null });
    }, translate("mgmt.products.updated"));
    if (ok) await onSaved(updated.data);
  };
  return (
    <div className="management-panel">
      <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
        <fieldset className="dialog-fieldset" disabled={action.busy}>
          <div className="form-grid">
            <FormField label={translate("mgmt.products.productName")}>
              <TextInput required maxLength={180} {...bind("name")} />
            </FormField>
            <FormField label={translate("product.category")}>
              <Select
                required
                {...bind("categoryId")}
                options={categories.map((category) => ({ value: category.id, label: category.name }))}
                placeholder={translate("product.chooseCategory")}
              />
            </FormField>
          </div>
          <FormField label={translate("product.description")}>
            <TextArea maxLength={2000} {...bind("description")} />
          </FormField>
          <h3 className="form-section-title">{translate("product.sourcing")}</h3>
          <div className="form-grid">
            <FormField label={translate("product.origin")}>
              <TextInput maxLength={120} {...bind("origin")} />
            </FormField>
            <FormField label={translate("product.season")}>
              <TextInput maxLength={80} {...bind("season")} />
            </FormField>
            <FormField label={translate("product.grade")}>
              <TextInput maxLength={80} {...bind("grade")} />
            </FormField>
            <FormField label={translate("product.packedOn")}>
              <DatePicker max={localDate()} {...bind("packedOn")} />
            </FormField>
            <FormField label={translate("product.certification")}>
              <TextInput maxLength={120} {...bind("certificationName")} />
            </FormField>
            <FormField label={translate("product.certificationReference")}>
              <TextInput maxLength={160} {...bind("certificationReference")} />
            </FormField>
          </div>
          <FormField label={translate("product.storage")}>
            <TextArea maxLength={500} {...bind("storageInstructions")} />
          </FormField>
          <p className="muted">{translate("product.certificationNote")}</p>
          <Checkbox label={translate("mgmt.products.availableOnSave")} {...bindCheck("isActive")} />
        </fieldset>
        <FormActions error={action.error} busy={action.busy} submitLabel={translate("mgmt.products.saveProduct")} />
        <div className="modal__actions">
          <Button variant="danger" disabled={action.busy} onClick={() => setConfirming(true)}>
            {translate("mgmt.products.deleteProduct")}
          </Button>
        </div>
      </ValidatedForm>
      {confirming && (
        <ConfirmDialog
          title={translate("mgmt.common.deleteTitle", { action: translate("mgmt.common.delete"), name: product.name })}
          message={translate("mgmt.products.deleteMessage", { name: product.name })}
          confirmLabel={translate("mgmt.common.delete")}
          onClose={() => setConfirming(false)}
          onConfirm={async () => {
            await allApi.products.remove(productId);
            toast.success(translate("mgmt.products.deleted"));
            await onDeleted();
          }}
        />
      )}
    </div>
  );
}
