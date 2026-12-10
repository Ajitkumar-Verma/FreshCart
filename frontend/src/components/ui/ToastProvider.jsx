import { useEffect, useRef, useState } from "react";
import { toast } from "../../features/toast";
import { Icon } from "./Icon";
const titles = {
  success: "Success",
  error: "Something went wrong",
  warning: "Please check",
  info: "Information",
};
function Toast({ item, onClose }) {
  const close = useRef(onClose);
  close.current = onClose;
  useEffect(() => {
    const timer = setTimeout(() => close.current(), 5000);
    return () => clearTimeout(timer);
  }, [item.id]);
  return (
    <div
      className={"toast toast--" + item.type}
      role={item.type === "error" ? "alert" : "status"}
    >
      <span className="toast__icon" aria-hidden="true">
        {item.type === "success" ? "✓" : item.type === "info" ? "i" : "!"}
      </span>
      <div>
        <strong>{titles[item.type]}</strong>
        <p>{item.message}</p>
      </div>
      <button type="button" onClick={onClose} aria-label="Dismiss message">
        <Icon name="close" size={18} />
      </button>
    </div>
  );
}
export function ToastProvider({ children }) {
  const [items, setItems] = useState([]);
  const stack = useRef(null);
  useEffect(() => {
    const element = stack.current;
    if (!element?.showPopover) return;
    if (element.matches(":popover-open")) element.hidePopover();
    if (items.length) element.showPopover();
  }, [items]);
  useEffect(
    () =>
      toast.subscribe((item) =>
        setItems((current) =>
          [
            ...current.filter((entry) => entry.message !== item.message),
            { ...item, id: crypto.randomUUID() },
          ].slice(-4),
        ),
      ),
    [],
  );
  return (
    <>
      {children}
      <div
        ref={stack}
        popover="manual"
        className="toast-stack"
        aria-label="Notifications"
      >
        {items.map((item) => (
          <Toast
            key={item.id}
            item={item}
            onClose={() =>
              setItems((current) =>
                current.filter((entry) => entry.id !== item.id),
              )
            }
          />
        ))}
      </div>
    </>
  );
}
