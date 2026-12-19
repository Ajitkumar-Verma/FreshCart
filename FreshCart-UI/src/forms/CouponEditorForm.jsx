import { allApi } from "../api/allApi";
import { Checkbox, DateTimePicker, FormField, Select, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { discountTypes } from "../config/commerce";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";
import { localDate } from "../utils/format";

export function CouponEditorForm({ item, isAdmin, shops, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind, bindCheck } = useFormValues(
    item
      ? {
          ...item,
          shopId: item.shopId || "",
          discountType: String(item.discountType),
          startsAt: item.startsAt?.slice(0, 16) || "",
          endsAt: item.endsAt?.slice(0, 16) || "",
          usageLimit: item.usageLimit ?? "",
        }
      : {
          shopId: "",
          code: "",
          discountType: String(discountTypes.percentage),
          discountValue: "",
          minimumOrder: 0,
          startsAt: `${localDate()}T00:00`,
          endsAt: `${localDate(30)}T23:59`,
          usageLimit: "",
          isActive: true,
        },
  );
  const percent = Number(values.discountType) === discountTypes.percentage;
  const save = async () => {
    const body = {
      ...values,
      shopId: values.shopId || null,
      discountType: Number(values.discountType),
      discountValue: Number(values.discountValue),
      minimumOrder: Number(values.minimumOrder || 0),
      startsAt: new Date(values.startsAt).toISOString(),
      endsAt: new Date(values.endsAt).toISOString(),
      usageLimit: values.usageLimit === "" ? null : Number(values.usageLimit),
    };
    const ok = await action.run(
      () => (item ? allApi.coupons.update(item.id, body) : allApi.coupons.create(body)),
      translate(item ? "mgmt.coupons.updated" : "mgmt.coupons.created"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate(isAdmin ? "mgmt.coupons.shopOptional" : "mgmt.coupons.shop")}>
          <Select
            required={!isAdmin}
            {...bind("shopId")}
            options={shops.map((shop) => ({ value: shop.id, label: shop.name }))}
            placeholder={translate(isAdmin ? "mgmt.coupons.platformWide" : "mgmt.scope.chooseShop")}
          />
        </FormField>
        <div className="form-grid">
          <FormField label={translate("mgmt.coupons.code")}>
            <TextInput
              required
              maxLength={40}
              autoCapitalize="characters"
              {...bind("code")}
              onChange={(event) => bind("code").onChange({ target: { value: event.target.value.toUpperCase() } })}
            />
          </FormField>
          <FormField label={translate("mgmt.coupons.type")}>
            <Select
              required
              {...bind("discountType")}
              options={[
                { value: String(discountTypes.percentage), label: translate("mgmt.coupons.percent") },
                { value: String(discountTypes.fixed), label: translate("mgmt.coupons.fixed") },
              ]}
            />
          </FormField>
          <FormField label={translate(percent ? "mgmt.coupons.valuePercent" : "mgmt.coupons.valueAmount")}>
            <TextInput required type="number" inputMode="decimal" min="0.01" step="0.01" max={percent ? 100 : undefined} {...bind("discountValue")} />
          </FormField>
          <FormField label={translate("mgmt.coupons.minimum")}>
            <TextInput type="number" inputMode="decimal" min="0" step="0.01" {...bind("minimumOrder")} />
          </FormField>
          <FormField label={translate("mgmt.coupons.starts")}>
            <DateTimePicker required max={values.endsAt || undefined} {...bind("startsAt")} />
          </FormField>
          <FormField label={translate("mgmt.coupons.ends")}>
            <DateTimePicker required min={values.startsAt || undefined} {...bind("endsAt")} />
          </FormField>
          <FormField label={translate("mgmt.coupons.usageLimit")} hint={translate("mgmt.common.optional")}>
            <TextInput type="number" inputMode="numeric" min="1" step="1" {...bind("usageLimit")} />
          </FormField>
        </div>
        <Checkbox label={translate("mgmt.coupons.available")} {...bindCheck("isActive")} />
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate(item ? "mgmt.coupons.save" : "mgmt.coupons.create")} />
    </ValidatedForm>
  );
}
