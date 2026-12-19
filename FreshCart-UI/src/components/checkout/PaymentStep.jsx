import { translate } from "../../translations/index.js";
import { Icon } from "../Icon";

/** Step 3: payment method cards, followed by coupons and rewards (children). */
export function PaymentStep({ paymentAvailability, paymentError, paymentMethod, setPaymentMethod, children }) {
  const online = Boolean(paymentAvailability?.razorpayAvailable);
  const methods = [
    { value: "0", icon: "gift", title: translate("store.payment.cod"), hint: translate("store.payment.codHint"), disabled: false },
    {
      value: "1",
      icon: "shield",
      title: translate("store.payment.online"),
      hint: translate(online ? "store.payment.onlineHint" : "store.payment.unavailable"),
      disabled: !online,
    },
  ];
  return (
    <div className="step-panel">
      <div className="step-panel__heading">
        <div>
          <h2>{translate("store.checkout.paymentTitle")}</h2>
          <p className="muted">{translate("store.checkout.paymentHint")}</p>
        </div>
      </div>
      <div className="choice-grid" role="radiogroup" aria-label={translate("store.checkout.paymentTitle")}>
        {methods.map((method) => (
          <label
            key={method.value}
            className={"choice-card" + (paymentMethod === method.value ? " is-selected" : "") + (method.disabled ? " is-disabled" : "")}
          >
            <input
              type="radio"
              name="paymentMethod"
              value={method.value}
              disabled={method.disabled}
              checked={paymentMethod === method.value}
              onChange={() => setPaymentMethod(method.value)}
            />
            <span className="choice-card__body">
              <span className="choice-card__title"><Icon name={method.icon} size={16} /> {method.title}</span>
              <span className="muted">{method.hint}</span>
            </span>
          </label>
        ))}
      </div>
      {!online && paymentError && (
        <p className="muted">{translate("store.payment.loadFailed", { message: paymentError })}</p>
      )}
      {children}
    </div>
  );
}
