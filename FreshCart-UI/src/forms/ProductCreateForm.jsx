import { useEffect } from "react";
import { shopApi } from "../api/shopApi";
import { DatePicker, FormField, Select, TextArea, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";
import { localDate } from "../utils/format";
import { initial } from "../pages/management/managementDefaults";

export function ProductCreateForm({ categories, shops, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, set, bind } = useFormValues({
    ...initial.product,
    shopId: shops.length === 1 ? shops[0].id : "",
    categoryId: "",
  });
  useEffect(() => {
    if (!values.shopId && shops.length === 1) set("shopId", shops[0].id);
  }, [shops]);
  const save = async () => {
    const ok = await action.run(
      () =>
        shopApi.createProduct({
          ...values,
          packedOn: values.packedOn || null,
          unitQuantity: Number(values.unitQuantity),
          unitPrice: Number(values.unitPrice),
        }),
      translate("mgmt.products.created"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <div className="form-grid">
          <FormField label={translate("product.shop")}>
            <Select required {...bind("shopId")} options={shops.map((shop) => ({ value: shop.id, label: shop.name }))} placeholder={translate("mgmt.scope.chooseShop")} />
          </FormField>
          <FormField label={translate("product.category")} hint={categories.length ? undefined : translate("product.noCategories")}>
            <Select
              required
              disabled={!categories.length}
              {...bind("categoryId")}
              options={categories.map((category) => ({ value: category.id || category.categoryId, label: category.name }))}
              placeholder={translate(categories.length ? "product.chooseCategory" : "product.noCategoriesShort")}
            />
          </FormField>
          <FormField label={translate("product.name")}>
            <TextInput required maxLength={180} {...bind("name")} />
          </FormField>
          <FormField label={translate("product.sku")}>
            <TextInput required maxLength={60} {...bind("sku")} />
          </FormField>
          <FormField label={translate("product.unitName")}>
            <TextInput required maxLength={30} {...bind("unitName")} />
          </FormField>
          <FormField label={translate("product.unitQuantity")}>
            <TextInput required type="number" inputMode="decimal" min="0.001" step="any" {...bind("unitQuantity")} />
          </FormField>
          <FormField label={translate("product.unitPrice")}>
            <TextInput required type="number" inputMode="decimal" min="0" step="0.01" {...bind("unitPrice")} />
          </FormField>
          <FormField label={translate("product.currencyCode")}>
            <TextInput required maxLength={3} minLength={3} {...bind("currencyCode")} />
          </FormField>
        </div>
        <FormField label={translate("product.description")}>
          <TextArea maxLength={2000} {...bind("description")} />
        </FormField>
        <h3 className="form-section-title">{translate("product.sourcing")}</h3>
        <div className="form-grid">
          <FormField label={translate("product.origin")}>
            <TextInput maxLength={120} placeholder={translate("product.originExample")} {...bind("origin")} />
          </FormField>
          <FormField label={translate("product.season")}>
            <TextInput maxLength={80} placeholder={translate("product.seasonExample")} {...bind("season")} />
          </FormField>
          <FormField label={translate("product.grade")}>
            <TextInput maxLength={80} placeholder={translate("product.gradeExample")} {...bind("grade")} />
          </FormField>
          <FormField label={translate("product.packedOn")}>
            <DatePicker max={localDate()} {...bind("packedOn")} />
          </FormField>
          <FormField label={translate("product.certification")}>
            <TextInput maxLength={120} placeholder={translate("product.optional")} {...bind("certificationName")} />
          </FormField>
          <FormField label={translate("product.certificationReference")}>
            <TextInput maxLength={160} {...bind("certificationReference")} />
          </FormField>
        </div>
        <FormField label={translate("product.storage")}>
          <TextArea maxLength={500} placeholder={translate("product.storageExample")} {...bind("storageInstructions")} />
        </FormField>
        <p className="muted">{translate("product.certificationNote")}</p>
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} disabled={!categories.length} submitLabel={translate("product.create")} />
    </ValidatedForm>
  );
}
