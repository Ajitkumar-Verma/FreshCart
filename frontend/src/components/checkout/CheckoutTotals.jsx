import { TaxBreakdown } from "../../features/TaxBreakdown";
import { money } from "../../utils/format";
export function CheckoutTotals({
  busy,
  cart,
  couponCode,
  currency,
  currentQuote,
  ready,
  shopIds,
  showQuoteError = true,
  updating,
}) {
  return (
    <div className="card checkout-total" aria-live="polite">
      <h2>Order summary</h2>
      <button
        className="button button--purchase"
        form="checkout-form"
        type="submit"
        disabled={busy || updating || !currentQuote?.data}
      >
        {busy ? "Placing order…" : "Place your order"}
      </button>
      {currentQuote?.pending && (
        <p role="status">Checking totals and availability…</p>
      )}
      {showQuoteError && currentQuote?.error && (
        <p className="field__error" role="alert">
          {currentQuote.error}
        </p>
      )}
      {!ready && (
        <p className="muted">
          Select your address and delivery times to see delivery fees and the
          final total.
        </p>
      )}
      <dl className="amount-breakdown">
        <div>
          <dt>Items</dt>
          <dd>
            {money(currentQuote?.data?.subtotal ?? cart.subtotal, currency)}
          </dd>
        </div>
        <div>
          <dt>Delivery</dt>
          <dd>
            {currentQuote?.data
              ? money(currentQuote.data.deliveryFee, currency)
              : "To be calculated"}
          </dd>
        </div>
        <div>
          <dt>Discount {couponCode && `(${couponCode})`}</dt>
          <dd>
            {currentQuote?.data
              ? `−${money(currentQuote.data.discountAmount, currency)}`
              : "To be confirmed"}
          </dd>
        </div>
        <div className="amount-total">
          <dt>Grand total</dt>
          <dd>
            {currentQuote?.data
              ? money(currentQuote.data.grandTotal, currency)
              : "To be confirmed"}
          </dd>
        </div>
      </dl>
      {currentQuote?.data?.rewardsEligible && (
        <p>
          Rewards discount included above:{" "}
          {money(currentQuote.data.rewardPoints, currency)}. Estimated earnings:{" "}
          {currentQuote.data.estimatedPointsEarned} points after payment and
          full delivery.
        </p>
      )}
      {currentQuote?.data?.tax && (
        <TaxBreakdown tax={currentQuote.data.tax} currency={currency} />
      )}
      <small className="muted">
        One purchase, {shopIds.length} shop shipment
        {shopIds.length > 1 ? "s" : ""}. Availability and offers are checked
        again when you place the order.
      </small>
    </div>
  );
}
