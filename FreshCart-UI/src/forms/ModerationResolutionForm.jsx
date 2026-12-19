import { allApi } from "../api/allApi";
import { FormField, Select, TextArea } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";

export function ModerationResolutionForm({ kind, item, onSaved, onCancel }) {
  const disputes = kind === "disputes";
  const action = useFormAction();
  const { values, bind } = useFormValues({ status: disputes ? "2" : "1", resolution: "" });
  const options = disputes
    ? [
        { value: "2", label: translate("mgmt.queue.resolve") },
        { value: "3", label: translate("mgmt.queue.reject") },
        { value: "1", label: translate("mgmt.queue.underReview") },
      ]
    : [
        { value: "1", label: translate("mgmt.queue.resolve") },
        { value: "2", label: translate("mgmt.queue.dismiss") },
      ];
  const save = async () => {
    const body = { status: Number(values.status), resolution: values.resolution };
    const ok = await action.run(
      () => (disputes ? allApi.moderation.resolveDispute(item.id, body) : allApi.moderation.resolveReview(item.id, body)),
      translate("mgmt.queue.completed"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("mgmt.queue.decision")}>
          <Select required {...bind("status")} options={options} />
        </FormField>
        <FormField label={translate("mgmt.queue.resolution")}>
          <TextArea required maxLength={1000} {...bind("resolution")} />
        </FormField>
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate("mgmt.queue.saveResolution")} />
    </ValidatedForm>
  );
}
