import { useState } from "react";
import { qualityApi } from "../../api/qualityApi";
import { qualityResolutions } from "../../config/quality";
import { useFormSubmit } from "../../hooks/useFormSubmit";
import { translate } from "../../translations";
import { Button } from "../Button";
import { FormField, Select, TextArea } from "../FormField";
import { Modal } from "../Modal";
import { ModalFormActions } from "../ModalFormActions";
import { StatusChip } from "../StatusChip";
import { ValidatedForm } from "../ValidatedForm";

export function QualityCaseReview({ item, onSaved }) {
  const [open, setOpen] = useState(false),
    [resolution, setResolution] = useState("1"),
    [note, setNote] = useState("");
  const action = useFormSubmit();
  if (!item?.issueType) return null;
  const close = () => {
    if (!action.busy) setOpen(false);
  };
  return (
    <section className="card ord-quality">
      <header>
        <h4>{translate("acct.quality.type." + item.issueType)}</h4>
        {item.resolution > 0 && <StatusChip tone={item.resolution === 1 ? "success" : "warning"}>{translate("acct.quality.resolution." + item.resolution)}</StatusChip>}
      </header>
      <p>{translate("acct.quality.affected", { name: item.productName, quantity: item.affectedQuantity, unit: item.unitName })}</p>
      {item.resolution > 0 && item.resolutionNote && <p>{item.resolutionNote}</p>}
      <p className="muted">{translate("acct.quality.note")}</p>
      {item.canResolve && item.status === 0 && (
        <Button variant="secondary" onClick={() => setOpen(true)}>{translate("acct.quality.review")}</Button>
      )}
      {open && (
        <Modal title={translate("acct.quality.outcomeTitle")} size="sm" busy={action.busy} onClose={close}>
          <ValidatedForm
            errors={action.fieldErrors}
            onSubmit={(event) => {
              event.preventDefault();
              action.submit(async () => {
                const { data } = await qualityApi.resolve(item.id, { resolution: Number(resolution), note: note.trim() });
                await onSaved(data);
                setOpen(false);
                setNote("");
              });
            }}
          >
            <fieldset className="dialog-fieldset" disabled={action.busy}>
              <FormField label={translate("acct.quality.outcome")}>
                <Select
                  name="resolution"
                  required
                  value={resolution}
                  onChange={(event) => setResolution(event.target.value)}
                  options={qualityResolutions.map((value) => ({ value: String(value), label: translate("acct.quality.resolution." + value) }))}
                />
              </FormField>
              <FormField label={translate("acct.quality.explanation")} hint={translate("acct.quality.explanationHint")}>
                <TextArea name="note" required minLength={5} maxLength={1000} value={note} onChange={(event) => setNote(event.target.value)} />
              </FormField>
            </fieldset>
            <ModalFormActions busy={action.busy} busyLabel={translate("acct.saving")} label={translate("acct.quality.saveOutcome")} error={action.error} onCancel={close} />
          </ValidatedForm>
        </Modal>
      )}
    </section>
  );
}
