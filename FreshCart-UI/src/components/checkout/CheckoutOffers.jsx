import { Button } from "../Button";
import { Alert } from "../Alert";
import { Icon } from "../Icon";
import { FormField, TextInput } from "../FormField";
import { discountTypes } from "../../config/commerce";
import { translate } from "../../translations/index.js";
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
  const locked = busy || updating;
  return (
    <section className="detail-card checkout-savings">
      <h3><Icon name="tag" size={18} /> {translate("store.offers.title")}</h3>
      <p className="muted">{translate("store.offers.hint")}</p>
      {offerError && <Alert type="error">{translate("store.offers.failed", { message: offerError })}</Alert>}
      {!offers.length && !offerError && <p className="muted">{translate("store.offers.none")}</p>}
      <div className="offer-list">
        {offers.map((offer) => (
          <article className={"offer-card" + (couponCode === offer.code ? " offer-card--selected" : "")} key={offer.id}>
            <div>
              <strong>{offer.code}</strong>
              <span className="offer-saving">{translate("store.offers.save", { amount: money(offer.estimatedDiscount, offer.currencyCode) })}</span>
            </div>
            <p>
              {offer.discountType === discountTypes.percentage
                ? translate("store.offers.percentOff", { value: offer.discountValue })
                : translate("store.offers.amountOff", { value: money(offer.discountValue, offer.currencyCode) })}{" "}
              · {offer.shopName || translate("store.offers.allShops")}
            </p>
            <small>
              {translate("store.offers.minimum", { amount: money(offer.minimumOrder, offer.currencyCode), date: dateOnly(offer.endsAt) })}
            </small>
            <Button
              variant="secondary"
              size="small"
              disabled={locked || couponCode === offer.code}
              onClick={() => applyCoupon(offer.code)}
            >
              {translate(couponCode === offer.code ? "store.offers.selected" : "store.offers.apply")}
            </Button>
          </article>
        ))}
      </div>
      <div className="inline-field">
        <FormField label={translate("store.offers.another")}>
          <TextInput
            form="coupon-field"
            maxLength={40}
            autoComplete="off"
            value={couponDraft}
            disabled={locked}
            onChange={(event) => setCouponDraft(event.target.value.toUpperCase())}
            onKeyDown={(event) => {
              if (event.key === "Enter") {
                event.preventDefault();
                if (couponDraft.trim()) applyCoupon(couponDraft);
              }
            }}
          />
        </FormField>
        <Button variant="secondary" disabled={locked || !couponDraft.trim()} onClick={() => applyCoupon(couponDraft)}>
          {translate("store.offers.applyCode")}
        </Button>
      </div>
      {couponCode && (
        <button type="button" className="text-button danger-text" disabled={locked} onClick={() => applyCoupon("")}>
          {translate("store.offers.remove", { code: couponCode })}
        </button>
      )}
    </section>
  );
}
