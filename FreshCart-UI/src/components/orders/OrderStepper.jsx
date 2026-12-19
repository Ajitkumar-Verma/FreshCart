import { translate } from "../../translations";
import { Icon } from "../Icon";
import { orderStatusLabel, orderSteps } from "./orderStatus";

/** Progress through the fulfilment states; a cancelled order shows a single cancelled marker. */
export function OrderStepper({ status }) {
  if (status === 6)
    return (
      <p className="ord-cancelled" role="status">
        <Icon name="close" size={16} /> {orderStatusLabel(6)}
      </p>
    );
  return (
    <ol className="ord-stepper" aria-label={translate("acct.ord.progress")}>
      {orderSteps.map((step) => (
        <li
          key={step}
          className={step < status ? "is-done" : step === status ? "is-active" : ""}
          aria-current={step === status ? "step" : undefined}
        >
          <span className="ord-stepper__dot" aria-hidden="true">
            {step < status && <Icon name="check" size={12} />}
          </span>
          <span className="ord-stepper__label">{orderStatusLabel(step)}</span>
        </li>
      ))}
    </ol>
  );
}
