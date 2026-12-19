import { TaxBreakdown } from "../orders/TaxBreakdown";
import { Alert } from "../Alert";
import { translate } from "../../translations/index.js";
import { money } from "../../utils/format";

export function CheckoutTotals({
  cart,
  couponCode,
  currency,
  currentQuote,
  ready,
  shopIds,
  showQuoteError = true,
}) {
  const data = currentQuote?.data;
  return (
    <div className="detail-card checkout-total" aria-live="polite">
      <h2>{translate("store.totals.title")}</h2>
      {currentQuote?.pending && (
        <p className="muted" role="status">{translate("store.totals.checking")}</p>
      )}
      {showQuoteError && currentQuote?.error && <Alert type="error">{currentQuote.error}</Alert>}
      {!ready && <p className="muted">{translate("store.totals.needDetails")}</p>}
      <dl className="amount-breakdown">
        <div>
          <dt>{translate("store.totals.items")}</dt>
          <dd>{money(data?.subtotal ?? cart.subtotal, currency)}</dd>
        </div>
        <div>
          <dt>{translate("store.totals.delivery")}</dt>
          <dd>{data ? money(data.deliveryFee, currency) : translate("store.totals.toCalculate")}</dd>
        </div>
        <div>
          <dt>{translate("store.totals.discount")} {couponCode && `(${couponCode})`}</dt>
          <dd>{data ? `−${money(data.discountAmount, currency)}` : translate("store.totals.toConfirm")}</dd>
        </div>
        <div className="amount-total">
          <dt>{translate("store.totals.grandTotal")}</dt>
          <dd>{data ? money(data.grandTotal, currency) : translate("store.totals.toConfirm")}</dd>
        </div>
      </dl>
      {data?.rewardsEligible && (
        <p>
          {translate("store.totals.rewards", {
            discount: money(data.rewardPoints, currency),
            points: data.estimatedPointsEarned,
          })}
        </p>
      )}
      {data?.tax && <TaxBreakdown tax={data.tax} currency={currency} />}
      <small className="muted">{translate("store.totals.footnote", { count: shopIds.length })}</small>
    </div>
  );
}
