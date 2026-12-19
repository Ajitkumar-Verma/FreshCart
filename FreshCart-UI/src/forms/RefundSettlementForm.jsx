import { allApi } from "../api/allApi";
import { FormField, Select, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";

export function RefundSettlementForm({ item, onSaved, onCancel }) {
  const action = useFormAction();
  const { values, bind } = useFormValues({ status: "1", gatewayReference: "" });
  const save = async () => {
    const ok = await action.run(
      () =>
        allApi.moderation.settleRefund(item.id, {
          status: Number(values.status),
          gatewayReference: values.gatewayReference || null,
        }),
      translate("mgmt.queue.refundUpdated"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("mgmt.queue.decision")}>
          <Select
            required
            {...bind("status")}
            options={[
              { value: "1", label: translate("mgmt.queue.markCompleted") },
              { value: "2", label: translate("mgmt.queue.reject") },
            ]}
          />
        </FormField>
        <FormField label={translate("mgmt.queue.gatewayReference")} hint={translate("mgmt.common.optional")}>
          <TextInput maxLength={120} {...bind("gatewayReference")} />
        </FormField>
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate("mgmt.queue.saveSettlement")} />
    </ValidatedForm>
  );
}
