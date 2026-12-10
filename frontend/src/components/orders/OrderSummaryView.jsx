import { OrderRewardsSummary } from "./OrderRewardsSummary";
import { money } from "../../utils/format";
import { TaxBreakdown } from "../../features/TaxBreakdown";
import { paymentStates } from "../../constants/commerce";
import { OrderTimeline } from "./OrderTimeline";
export function OrderSummaryView({ order }) {
  const invoice = order.document,
    address = invoice?.deliveryAddress,
    currency = order.currencyCode;
  return (
    <>
      <div className="order-overview">
        <div>
          <h3>Ship to</h3>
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
                <p>
                  <strong>Delivery instructions:</strong>{" "}
                  {address.deliveryInstructions}
                </p>
              )}
            </>
          ) : (
            <p className="muted">
              Delivery details were not recorded for this older order.
            </p>
          )}
        </div>
        <div>
          <h3>Payment method</h3>
          <p>{order.paymentMethod === 1 ? "Razorpay" : "Cash on delivery"}</p>
          <span className="status-pill">
            {paymentStates[order.paymentStatus] || "Pending"}
          </span>
          {invoice && (
            <p className="muted">
              Paid {money(invoice.amountPaid, currency)}
              <br />
              Due {money(invoice.amountDue, currency)}
            </p>
          )}
        </div>
        <div>
          <h3>Order summary</h3>
          <dl className="amount-breakdown">
            <div>
              <dt>Items subtotal</dt>
              <dd>{money(order.subtotal, currency)}</dd>
            </div>
            <div>
              <dt>Delivery</dt>
              <dd>{money(order.deliveryFee, currency)}</dd>
            </div>
            <div>
              <dt>
                Discount
                {invoice?.couponCode ? " (" + invoice.couponCode + ")" : ""}
              </dt>
              <dd>−{money(order.discountAmount, currency)}</dd>
            </div>
            <div className="amount-total">
              <dt>Grand total</dt>
              <dd>{money(order.grandTotal, currency)}</dd>
            </div>
          </dl>
          <OrderRewardsSummary order={order} />
          {invoice?.tax ? (
            <TaxBreakdown tax={invoice.tax} currency={currency} />
          ) : (
            order.includedGstAmount != null && (
              <p>Includes GST {money(order.includedGstAmount, currency)}</p>
            )
          )}
        </div>
      </div>
      <OrderTimeline entries={invoice?.timeline || []} />
    </>
  );
}
