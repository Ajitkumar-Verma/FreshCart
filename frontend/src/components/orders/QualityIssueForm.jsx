import { useRef, useState } from "react";
import { qualityApi } from "../../apis/qualityApi";
import { FormField, Select, TextInput, TextArea } from "../ui/FormField";
import { Modal } from "../ui/Modal";
import { Button } from "../ui/Button";
import { qualityIssueTypes } from "../../constants/quality";

export function QualityIssueForm({ orderId, onSaved }) {
  const [open, setOpen] = useState(false),
    [items, setItems] = useState([]),
    [itemId, setItemId] = useState("");
  const [issueType, setIssueType] = useState("1"),
    [quantity, setQuantity] = useState("1"),
    [message, setMessage] = useState("");
  const [file, setFile] = useState(null),
    [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  const saved = useRef(null);
  const item = items.find((entry) => entry.id === itemId);
  const begin = async () => {
    setOpen(true);
    setBusy(true);
    setError("");
    try {
      const { data } = await qualityApi.order(orderId);
      setItems(
        data.shopOrders
          .filter((shipment) => shipment.status === 5)
          .flatMap((shipment) =>
            shipment.items.map((item) => ({
              ...item,
              shopOrderId: shipment.id,
            })),
          ),
      );
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  const submit = async (event) => {
    event.preventDefault();
    if (busy || !item) return;
    setBusy(true);
    setError("");
    try {
      if (
        file &&
        (file.size > 5 * 1024 * 1024 ||
          !["image/jpeg", "image/png", "application/pdf"].includes(file.type))
      )
        throw new Error("Choose a JPEG, PNG or PDF up to 5 MB.");
      if (!saved.current) {
        const result = await qualityApi.create(orderId, {
          shopOrderId: item.shopOrderId,
          orderItemId: item.id,
          issueType: Number(issueType),
          affectedQuantity: Number(quantity),
          subject: `Quality report: ${item.productName}`,
          message: message.trim(),
        });
        saved.current = {
          caseId: result.data.case.id,
          messageId: result.data.messages[0]?.id,
        };
      }
      if (file)
        await qualityApi.attach(
          saved.current.caseId,
          saved.current.messageId,
          file,
        );
      await onSaved(saved.current.caseId);
      setOpen(false);
      saved.current = null;
      setMessage("");
      setFile(null);
    } catch (exception) {
      setError(
        (saved.current
          ? "Your report is saved. Retry the evidence upload, or close this window and open the saved conversation. "
          : "") + exception.message,
      );
    } finally {
      setBusy(false);
    }
  };
  return (
    <>
      <Button variant="secondary" onClick={begin}>
        Report item quality or shortage
      </Button>
      {open && (
        <Modal
          title="Report a product issue"
          onClose={() => {
            if (!busy) {
              setOpen(false);
              if (saved.current) {
                onSaved(saved.current.caseId);
                saved.current = null;
              }
            }
          }}
        >
          <form className="form-card" onSubmit={submit}>
            <fieldset disabled={busy || Boolean(saved.current)}>
              <FormField label="Delivered item">
                <Select
                  required
                  value={itemId}
                  onChange={(event) => {
                    setItemId(event.target.value);
                    setQuantity(
                      String(
                        Math.min(
                          1,
                          items.find((item) => item.id === event.target.value)
                            ?.quantity || 1,
                        ),
                      ),
                    );
                  }}
                  options={items.map((item) => ({
                    value: item.id,
                    label: `${item.productName} · ${item.quantity} ${item.unitName}`,
                  }))}
                />
              </FormField>
              <FormField label="Issue">
                <Select
                  required
                  value={issueType}
                  onChange={(event) => setIssueType(event.target.value)}
                  options={Object.entries(qualityIssueTypes).map(
                    ([value, label]) => ({ value, label }),
                  )}
                />
              </FormField>
              <FormField label="Affected quantity">
                <TextInput
                  required
                  type="number"
                  min="0.001"
                  step="0.001"
                  max={item?.quantity}
                  value={quantity}
                  onChange={(event) => setQuantity(event.target.value)}
                />
              </FormField>
              <FormField label="What happened?">
                <TextArea
                  required
                  minLength={5}
                  maxLength={2000}
                  value={message}
                  onChange={(event) => setMessage(event.target.value)}
                />
              </FormField>
            </fieldset>
            <FormField
              label="Optional private evidence"
              hint="JPEG, PNG or PDF up to 5 MB. The file is available only to participants authorized for this case."
            >
              <input
                type="file"
                disabled={busy}
                accept="image/jpeg,image/png,application/pdf"
                onChange={(event) => setFile(event.target.files?.[0] || null)}
              />
            </FormField>
            {!items.length && !busy && (
              <p>
                Only delivered items can be reported. Use general order support
                for other help.
              </p>
            )}
            {error && (
              <p className="field__error" role="alert">
                {error}
              </p>
            )}
            <Button disabled={busy || !item}>
              {saved.current ? "Finish saved report" : "Submit quality report"}
            </Button>
          </form>
        </Modal>
      )}
    </>
  );
}
