import { maximumSelectedCartProducts } from "../../config/commerce";
import { translate } from "../../translations/index.js";
import { money } from "../../utils/format";
import { Alert } from "../Alert";
import { Button } from "../Button";

function summary(items) {
  const currencies = [...new Set(items.map((item) => item.currencyCode))];
  const count = items.reduce((sum, item) => sum + Number(item.quantity), 0);
  const total = items.reduce((sum, item) => sum + Number(item.lineTotal), 0);
  const blocked =
    items.length > maximumSelectedCartProducts ||
    !items.length ||
    currencies.length > 1 ||
    items.some((item) => !item.isAvailable);
  const label = currencies.length <= 1 ? money(total, currencies[0] || "INR") : translate("store.cart.mixed");
  return { currencies, count, blocked, label };
}

/** Order summary card shown beside the cart from 1024 px. */
export function CartSubtotal({ items, onCheckout, disabled }) {
  const { currencies, count, blocked, label } = summary(items);
  return (
    <aside className="cart-summary card" aria-label={translate("store.cart.summary")}>
      <h2>{translate("store.cart.summary")}</h2>
      <dl className="amount-breakdown">
        <div>
          <dt>{translate("store.cart.items", { count })}</dt>
          <dd>{label}</dd>
        </div>
        <div>
          <dt>{translate("store.cart.delivery")}</dt>
          <dd className="muted">{translate("store.cart.atCheckout")}</dd>
        </div>
        <div className="amount-total">
          <dt>{translate("store.cart.subtotal")}</dt>
          <dd>{label}</dd>
        </div>
      </dl>
      <p className="muted">{translate("store.cart.selected", { count: items.length })}</p>
      {items.length > maximumSelectedCartProducts && (
        <Alert type="warning">{translate("store.cart.tooMany", { max: maximumSelectedCartProducts })}</Alert>
      )}
      {currencies.length > 1 && <Alert type="warning">{translate("store.cart.singleCurrency")}</Alert>}
      <Button className="cart-summary__cta" size="large" fullWidth variant="purchase" disabled={disabled || blocked} onClick={onCheckout}>
        {translate("store.cart.proceed", { count })}
      </Button>
      <small className="muted">{translate("store.cart.unselected")}</small>
    </aside>
  );
}

/** Sticky total and checkout button for phones and tablets. */
export function CartCheckoutBar({ items, onCheckout, disabled }) {
  const { count, blocked, label } = summary(items);
  return (
    <div className="sticky-actions cart-bar">
      <div className="cart-bar__total">
        <small className="muted">{translate("store.cart.items", { count })}</small>
        <strong>{label}</strong>
      </div>
      <Button variant="purchase" disabled={disabled || blocked} onClick={onCheckout}>
        {translate("store.cart.proceedShort")}
      </Button>
    </div>
  );
}
