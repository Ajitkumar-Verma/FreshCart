import { useEffect, useId, useRef } from "react";
import { createPortal } from "react-dom";
import { translate } from "../translations";
import { Icon } from "./Icon";

export function Modal({
  title,
  children,
  onClose,
  busy = false,
  size = "md",
  wide = false,
  footer,
}) {
  const ref = useRef(null),
    titleId = useId();
  const closeRef = useRef(onClose);
  closeRef.current = onClose;
  useEffect(() => {
    const dialog = ref.current,
      previous = document.activeElement,
      oldOverflow = document.body.style.overflow;
    dialog.showModal();
    document.body.style.overflow = "hidden";
    return () => {
      dialog.close();
      document.body.style.overflow = oldOverflow;
      previous?.focus?.();
    };
  }, []);
  const modalSize = wide ? "lg" : size;
  return createPortal(
    <dialog
      ref={ref}
      className={"modal modal--" + modalSize}
      aria-labelledby={titleId}
      onCancel={(event) => {
        event.preventDefault();
        if (!busy) closeRef.current();
      }}
      onClick={(event) => {
        if (event.target === ref.current && !busy) {
          const rect = ref.current.getBoundingClientRect();
          if (
            event.clientX < rect.left ||
            event.clientX > rect.right ||
            event.clientY < rect.top ||
            event.clientY > rect.bottom
          )
            closeRef.current();
        }
      }}
    >
      <span className="modal__grab" aria-hidden="true" />
      <header className="modal__header">
        <h2 id={titleId}>{title}</h2>
        <button
          type="button"
          className="icon-button"
          aria-label={translate("common.close")}
          disabled={busy}
          onClick={onClose}
        >
          <Icon name="close" />
        </button>
      </header>
      <div className="modal__body">{children}</div>
      {footer && <footer className="modal__footer">{footer}</footer>}
    </dialog>,
    document.body,
  );
}
