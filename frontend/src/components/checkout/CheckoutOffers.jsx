import { Button } from "../../components/ui/Button";
import { FormField, TextInput } from "../../components/ui/FormField";
import { discountTypes } from "../../constants/commerce";
import { dateOnly, money } from "../../utils/format";
export function CheckoutOffers({
  applyCoupon,
  busy,
  couponCode,
  couponDraft,
  offerError,
  offers,
  setCouponDraft,
  updating,
}) {
  return (
    <div className="card">
      <h2>Coupons & offers</h2>
      <p className="muted">Apply one offer to this purchase.</p>
      {offerError && (
        <p className="field__error" role="alert">
          Offers could not load: {offerError}
        </p>
      )}
      {!offers.length && !offerError && (
        <p className="muted">
          No offers currently match your basket. You can still enter a code.
        </p>
      )}
      <div className="offer-list">
        {offers.map((offer) => (
          <article
            className={`offer-card ${couponCode === offer.code ? "offer-card--selected" : ""}`}
            key={offer.id}
          >
            <div>
              <strong>{offer.code}</strong>
              <span className="offer-saving">
                Save {money(offer.estimatedDiscount, offer.currencyCode)}
              </span>
            </div>
            <p>
              {offer.discountType === discountTypes.percentage
                ? `${offer.discountValue}% off`
                : `${money(offer.discountValue, offer.currencyCode)} off`}{" "}
              · {offer.shopName || "All shops"}
            </p>
            <small>
              Minimum {money(offer.minimumOrder, offer.currencyCode)} · Ends{" "}
              {dateOnly(offer.endsAt)}
            </small>
            <Button
              type="button"
              variant="secondary"
              disabled={busy || updating || couponCode === offer.code}
              onClick={() => applyCoupon(offer.code)}
            >
              {couponCode === offer.code ? "Selected" : "Apply offer"}
            </Button>
          </article>
        ))}
      </div>
      <FormField label="Have another coupon?">
        <TextInput
          maxLength={40}
          value={couponDraft}
          disabled={busy || updating}
          onChange={(event) => setCouponDraft(event.target.value.toUpperCase())}
        />
      </FormField>
      <div className="workflow-actions">
        <Button
          type="button"
          variant="secondary"
          disabled={busy || updating || !couponDraft.trim()}
          onClick={() => applyCoupon(couponDraft)}
        >
          Apply code
        </Button>
        {couponCode && (
          <button
            className="text-button"
            disabled={busy || updating}
            onClick={() => applyCoupon("")}
          >
            Remove {couponCode}
          </button>
        )}
      </div>
    </div>
  );
}
