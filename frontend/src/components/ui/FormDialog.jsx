import { useEffect, useRef, useState } from "react";
import { Modal } from "./Modal";
import { Icon } from "./Icon";
export function FormDialog({
  title,
  editKey,
  revision = 0,
  onClose,
  children,
  label,
  hideTrigger = false,
  busy = false,
}) {
  const [open, setOpen] = useState(Boolean(editKey));
  const previousKey = useRef(editKey),
    previousRevision = useRef(revision);
  useEffect(() => {
    if (editKey && editKey !== previousKey.current) setOpen(true);
    if (!editKey && previousKey.current) setOpen(false);
    previousKey.current = editKey;
  }, [editKey]);
  useEffect(() => {
    if (revision !== previousRevision.current) {
      setOpen(false);
      previousRevision.current = revision;
    }
  }, [revision]);
  const close = () => {
    setOpen(false);
    onClose?.();
  };
  return (
    <div className="form-dialog-launcher">
      {!hideTrigger && (
        <button
          className="button button--secondary"
          type="button"
          disabled={busy}
          onClick={() => setOpen(true)}
        >
          <Icon name="plus" size={17} />
          {label ||
            (/^(Shop|Branch|Product|Variant|Category|Coupon|Team member|Stock row|Delivery zone|Delivery time|Product image)$/.test(
              title,
            )
              ? "Add " + title.toLowerCase()
              : title)}
        </button>
      )}
      {open && (
        <Modal
          busy={busy}
          title={editKey ? "Edit " + title.toLowerCase() : title}
          onClose={close}
        >
          <fieldset className="dialog-fieldset" disabled={busy}>
            {typeof children === "function" ? children(close) : children}
          </fieldset>
        </Modal>
      )}
    </div>
  );
}
