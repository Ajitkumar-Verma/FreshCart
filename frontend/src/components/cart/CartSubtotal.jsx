import { maximumSelectedCartProducts } from "../../constants/commerce";
import { money } from "../../utils/format";
export function CartSubtotal({ items, onCheckout, disabled }) {
  const currencies = [...new Set(items.map((item) => item.currencyCode))];
  const count = items.reduce((sum, item) => sum + Number(item.quantity), 0);
  const total = items.reduce((sum, item) => sum + Number(item.lineTotal), 0);
  return (
    <aside className="basket-summary card">
      <h2>Order subtotal</h2>
      <p className="basket-subtotal">
        Subtotal ({count} item{count !== 1 ? "s" : ""}):{" "}
        <strong>
          {currencies.length <= 1
            ? money(total, currencies[0] || "INR")
            : "Mixed currencies"}
        </strong>
      </p>
      <p className="muted">
        {items.length} product{items.length !== 1 ? "s" : ""} selected. Delivery
        and discounts are calculated at checkout.
      </p>
      {items.length > maximumSelectedCartProducts && (
        <p className="field__error">
          Select up to {maximumSelectedCartProducts} products per checkout.
        </p>
      )}
      {currencies.length > 1 && (
        <p className="field__error">
          Select products in a single currency to continue.
        </p>
      )}
      <button
        className="button button--purchase"
        disabled={
          disabled ||
          items.length > maximumSelectedCartProducts ||
          !items.length ||
          currencies.length > 1 ||
          items.some((item) => !item.isAvailable)
        }
        onClick={onCheckout}
      >
        Proceed to buy
        {count ? " (" + count + (count === 1 ? " item)" : " items)") : ""}
      </button>
      <small>Unselected products stay in your cart.</small>
    </aside>
  );
}
