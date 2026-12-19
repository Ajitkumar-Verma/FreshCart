import { createContext, useContext, useEffect, useMemo, useRef, useState } from "react";
import { Toast } from "../components/Toast";
import { toast } from "../utils/toast";
import { translate } from "../translations";

const ToastContext = createContext(toast);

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
  const value = useMemo(() => toast, []);
  return (
    <ToastContext.Provider value={value}>
      {children}
      <div ref={stack} popover="manual" className="toast-stack" aria-label={translate("toast.region")}>
        {items.map((item) => (
          <Toast
            key={item.id}
            item={item}
            onClose={() => setItems((current) => current.filter((entry) => entry.id !== item.id))}
          />
        ))}
      </div>
    </ToastContext.Provider>
  );
}

export function useToast() {
  return useContext(ToastContext);
}
