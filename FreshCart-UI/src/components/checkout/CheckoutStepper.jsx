import { translate } from "../../translations/index.js";
import { Icon } from "../Icon";

/** Checkout steps. Completed steps can be revisited; later steps unlock as earlier ones are valid. */
export function CheckoutStepper({ steps, current, onSelect }) {
  return (
    <ol className="checkout-steps" aria-label={translate("store.checkout.steps")}>
      {steps.map((step, index) => {
        const done = index < current;
        const reachable = index <= current;
        return (
          <li key={step.key} className={"checkout-steps__item" + (index === current ? " is-active" : "") + (done ? " is-done" : "")}>
            <button
              type="button"
              disabled={!reachable}
              aria-current={index === current ? "step" : undefined}
              onClick={() => onSelect(index)}
            >
              <span className="checkout-steps__mark" aria-hidden="true">
                {done ? <Icon name="check" size={16} /> : index + 1}
              </span>
              <span className="checkout-steps__label">{step.label}</span>
            </button>
          </li>
        );
      })}
    </ol>
  );
}
