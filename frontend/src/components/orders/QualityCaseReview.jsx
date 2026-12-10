import { useState } from "react";
import { qualityApi } from "../../apis/qualityApi";
import { qualityIssueTypes, qualityResolutions } from "../../constants/quality";
import { Button } from "../ui/Button";
import { Modal } from "../ui/Modal";
import { FormField, Select, TextArea } from "../ui/FormField";

export function QualityCaseReview({ item, onSaved }) {
  const [open, setOpen] = useState(false),
    [resolution, setResolution] = useState("1"),
    [note, setNote] = useState("");
  const [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  if (!item?.issueType) return null;
  return (
    <section className="card">
      <h4>{qualityIssueTypes[item.issueType]}</h4>
      <p>
        {item.productName} · affected {item.affectedQuantity} {item.unitName}
      </p>
      {item.resolution > 0 && (
        <p>
          <strong>{qualityResolutions[item.resolution]}</strong>:{" "}
          {item.resolutionNote}
        </p>
      )}
      <p className="muted">
        Review outcomes record how the complaint was handled. Refunds and
        replacements require their separate recorded workflow; resolving this
        report does not transfer money or restock food.
      </p>
      {item.canResolve && item.status === 0 && (
        <Button variant="secondary" onClick={() => setOpen(true)}>
          Review quality report
        </Button>
      )}
      {open && (
        <Modal
          title="Quality report outcome"
          onClose={() => {
            if (!busy) setOpen(false);
          }}
        >
          <form
            className="form-card"
            onSubmit={async (event) => {
              event.preventDefault();
              if (busy) return;
              setBusy(true);
              setError("");
              try {
                const { data } = await qualityApi.resolve(item.id, {
                  resolution: Number(resolution),
                  note: note.trim(),
                });
                await onSaved(data);
                setOpen(false);
                setNote("");
              } catch (exception) {
                setError(exception.message);
              } finally {
                setBusy(false);
              }
            }}
          >
            <FormField label="Outcome">
              <Select
                required
                disabled={busy}
                value={resolution}
                onChange={(event) => setResolution(event.target.value)}
                options={Object.entries(qualityResolutions).map(
                  ([value, label]) => ({ value, label }),
                )}
              />
            </FormField>
            <FormField
              label="Explanation for the customer"
              hint="Describe the finding and any agreed next step. Escalation keeps the case open."
            >
              <TextArea
                required
                disabled={busy}
                minLength={5}
                maxLength={1000}
                value={note}
                onChange={(event) => setNote(event.target.value)}
              />
            </FormField>
            {error && (
              <p role="alert" className="field__error">
                {error}
              </p>
            )}
            <Button disabled={busy}>Save review outcome</Button>
          </form>
        </Modal>
      )}
    </section>
  );
}
