import { translate } from "../../translations";
import { money } from "../../utils/format";
import { Icon } from "../Icon";
import { StatusChip } from "../StatusChip";
import { OrderRewardsSummary } from "./OrderRewardsSummary";
import { OrderTimeline } from "./OrderTimeline";
import { paymentStatusLabel, paymentTone } from "./orderStatus";
import { TaxBreakdown } from "./TaxBreakdown";

/** Delivery address, payment and amounts as three cards, followed by the status timeline. */
export function OrderSummaryView({ order }) {
  const invoice = order.document,
    address = invoice?.deliveryAddress,
    currency = order.currencyCode;
  return (
    <>
      <div className="ord-overview">
        <section className="card ord-overview__card">
          <h3><Icon name="pin" size={18} /> {translate("acct.ord.shipTo")}</h3>
          {address ? (
            <>
              <address>
                <strong>{address.recipientName}</strong>
                <br />
                {address.addressLine}
                <br />
                {address.city}, {address.postalCode}
                <br />
                {address.phone}
              </address>
              {address.deliveryInstructions && (
                <p><strong>{translate("acct.address.instructions")}:</strong> {address.deliveryInstructions}</p>
              )}
            </>
          ) : (
            <p className="muted">{translate("acct.ord.noAddress")}</p>
          )}
        </section>
        <section className="card ord-overview__card">
          <h3><Icon name="receipt" size={18} /> {translate("acct.ord.payment")}</h3>
          <p>{translate(order.paymentMethod === 1 ? "acct.ord.razorpay" : "acct.ord.cash")}</p>
          <StatusChip tone={paymentTone[order.paymentStatus] || "neutral"}>{paymentStatusLabel(order.paymentStatus)}</StatusChip>
          {invoice && (
            <p className="muted">
              {translate("acct.ord.paid", { amount: money(invoice.amountPaid, currency) })}
              <br />
              {translate("acct.ord.due", { amount: money(invoice.amountDue, currency) })}
            </p>
          )}
        </section>
        <section className="card ord-overview__card">
          <h3><Icon name="tag" size={18} /> {translate("acct.ord.summary")}</h3>
          <dl className="amount-breakdown">
            <div><dt>{translate("acct.ord.items")}</dt><dd>{money(order.subtotal, currency)}</dd></div>
            <div><dt>{translate("acct.ord.delivery")}</dt><dd>{money(order.deliveryFee, currency)}</dd></div>
            <div>
              <dt>{translate("acct.ord.discount")}{invoice?.couponCode ? " (" + invoice.couponCode + ")" : ""}</dt>
              <dd>−{money(order.discountAmount, currency)}</dd>
            </div>
            <div className="amount-total"><dt>{translate("acct.ord.grandTotal")}</dt><dd>{money(order.grandTotal, currency)}</dd></div>
          </dl>
          <OrderRewardsSummary order={order} />
          {invoice?.tax ? (
            <TaxBreakdown tax={invoice.tax} currency={currency} />
          ) : (
            order.includedGstAmount != null && <p className="muted">{translate("acct.ord.includesGst", { amount: money(order.includedGstAmount, currency) })}</p>
          )}
        </section>
      </div>
      <OrderTimeline entries={invoice?.timeline || []} />
    </>
  );
}
