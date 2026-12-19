import { useEffect, useRef, useState } from "react";
import { translate } from "../translations";
import { Icon } from "./Icon";

const icons = { success: "success", error: "alert", warning: "alert", info: "info" };
/** Every message closes by itself after 3 seconds; hovering pauses it. */
const duration = 3000;

export function Toast({ item, onClose }) {
  const [paused, setPaused] = useState(false);
  const close = useRef(onClose);
  close.current = onClose;
  useEffect(() => {
    if (paused) return undefined;
    const timer = setTimeout(() => close.current(), duration);
    return () => clearTimeout(timer);
  }, [item.id, paused]);
  return (
    <div
      className={"toast toast--" + item.type}
      role={item.type === "error" ? "alert" : "status"}
      onMouseEnter={() => setPaused(true)}
      onMouseLeave={() => setPaused(false)}
    >
      <span className="toast__icon" aria-hidden="true">
        <Icon name={icons[item.type] || "info"} size={20} />
      </span>
      <div className="toast__body">
        <strong>{translate("toast." + item.type)}</strong>
        <p>{item.message}</p>
      </div>
      <button type="button" className="icon-button" onClick={onClose} aria-label={translate("toast.dismiss")}>
        <Icon name="close" size={18} />
      </button>
      <span
        className="toast__progress"
        style={{ animationDuration: duration + "ms", animationPlayState: paused ? "paused" : "running" }}
        aria-hidden="true"
      />
    </div>
  );
}
