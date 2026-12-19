import { allApi } from "../api/allApi";
import { Checkbox, DatePicker, FormField, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";

const time = (value) => (value?.length === 5 ? `${value}:00` : value);

export function DeliverySlotForm({ shopId, branchId, item, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind, bindCheck } = useFormValues({
    startsAt: item ? String(item.startsAt).slice(0, 5) : "09:00",
    endsAt: item ? String(item.endsAt).slice(0, 5) : "10:00",
    capacity: item?.capacity ?? 10,
    isActive: item?.isActive ?? true,
  });
  const save = async () => {
    const body = { ...values, startsAt: time(values.startsAt), endsAt: time(values.endsAt), capacity: Number(values.capacity) };
    const ok = await action.run(
      () =>
        item
          ? allApi.delivery.updateSlot(shopId, branchId, item.id, body)
          : allApi.delivery.createSlot(shopId, branchId, body),
      translate(item ? "mgmt.slots.updated" : "mgmt.slots.created"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <div className="form-grid">
          <FormField label={translate("mgmt.slots.starts")}>
            <DatePicker type="time" icon="clock" clearable={false} required {...bind("startsAt")} />
          </FormField>
          <FormField label={translate("mgmt.slots.ends")}>
            <DatePicker type="time" icon="clock" clearable={false} required min={values.startsAt} {...bind("endsAt")} />
          </FormField>
          <FormField label={translate("mgmt.slots.capacity")}>
            <TextInput required type="number" inputMode="numeric" min="1" step="1" {...bind("capacity")} />
          </FormField>
        </div>
        <Checkbox label={translate("mgmt.slots.active")} {...bindCheck("isActive")} />
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate(item ? "mgmt.slots.save" : "mgmt.slots.create")} />
    </ValidatedForm>
  );
}
