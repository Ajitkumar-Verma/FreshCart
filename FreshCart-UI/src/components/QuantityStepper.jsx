import { translate } from "../translations/index.js";
import { Icon } from "./Icon";

/** Minus / value / plus control. With removeAtMin the minus button becomes a trash button that reports 0. */
export function QuantityStepper({
  value,
  onChange,
  min = 1,
  max = 99,
  name = "",
  disabled = false,
  removeAtMin = false,
  size = "md",
}) {
  const quantity = Number(value) || 0;
  const atMin = quantity <= min;
  const removing = atMin && removeAtMin;
  const decrease = () => onChange(removing ? 0 : quantity - 1);

  return (
    <div className={"qty qty--" + size} role="group" aria-label={translate("store.qty.label", { name })}>
      <button
        type="button"
        className="qty__button"
        disabled={disabled || (atMin && !removeAtMin)}
        aria-label={translate(removing ? "store.qty.remove" : "store.qty.decrease", { name })}
        onClick={decrease}
      >
        <Icon name={removing ? "trash" : "minus"} size={16} />
      </button>
      <output className="qty__value" aria-live="polite">{quantity}</output>
      <button
        type="button"
        className="qty__button"
        disabled={disabled || quantity >= max}
        aria-label={translate("store.qty.increase", { name })}
        onClick={() => onChange(quantity + 1)}
      >
        <Icon name="plus" size={16} />
      </button>
    </div>
  );
}
