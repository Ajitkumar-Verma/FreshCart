import { OrderRewardsSummary } from "../components/orders/OrderRewardsSummary";
import { ShipmentTrackingView } from "./ShipmentTracking";
import { InvoiceRevisionHistory } from "../components/orders/InvoiceRevisionHistory";
import { TaxBreakdown, TaxShipmentDetails } from "./TaxBreakdown";
import { useEffect, useRef, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { orderStates, paymentStates } from "../constants/commerce";
import { dateOnly, dateTime, downloadBlob, money } from "../utils/format";

export function OrderDocumentView({ document: invoice }) {
  const printRef = useRef(null);
  const [downloading, setDownloading] = useState(false);
  const [error, setError] = useState("");
  const currency = invoice.totals.currencyCode;
  const address = invoice.deliveryAddress;
  useEffect(() => {
    const clear = () => printRef.current?.classList.remove("print-invoice");
    window.addEventListener("afterprint", clear);
    return () => window.removeEventListener("afterprint", clear);
  }, []);
  const download = async () => {
    setDownloading(true);
    setError("");
    try {
      downloadBlob(
        await allApi.orders.invoicePdf(invoice.orderId),
        `${invoice.documentNumber}.pdf`,
      );
    } catch (exception) {
      setError(exception.message);
    } finally {
      setDownloading(false);
    }
  };
  const print = () => {
    document
      .querySelectorAll(".print-invoice")
      .forEach((element) => element.classList.remove("print-invoice"));
    printRef.current.classList.add("print-invoice");
    window.print();
  };
  return (
    <div className="purchase-document">
      <div className="workflow-actions no-print">
        <Button disabled={downloading} onClick={download}>
          {downloading ? "Downloading…" : "Download invoice PDF"}
        </Button>
        <Button variant="secondary" onClick={print}>
          Print / Save as PDF
        </Button>
      </div>
      {error && (
        <p className="field__error no-print" role="alert">
          {error}
        </p>
      )}
      <div ref={printRef} className="invoice-content">
        <h2>FreshCart purchase invoice</h2>
        <p>
          <strong>{invoice.totals.orderNumber}</strong>
          <br />
          <small>
            {invoice.documentNumber}
            <br />
            Issued {dateTime(invoice.issuedAtUtc)}
          </small>
        </p>
        <InvoiceRevisionHistory invoice={invoice} />
        {!invoice.historicalDetailsAvailable && (
          <p className="alert">
            This older order has no saved purchaser, address, or seller details.
            Some shipment amounts are unavailable.
          </p>
        )}
        {invoice.historicalDetailsAvailable && (
          <div className="invoice-addresses">
            <div>
              <h3>Purchaser</h3>
              <p>
                {invoice.customerName}
                <br />
                {invoice.customerEmail}
              </p>
            </div>
            {address && (
              <div>
                <h3>Deliver to</h3>
                <p>
                  {address.recipientName}
                  <br />
                  {address.phone}
                  <br />
                  {address.addressLine}
                  <br />
                  {address.city} {address.postalCode}
                </p>
              </div>
            )}
          </div>
        )}
        {invoice.shipments.map((shipment, index) => (
          <section className="invoice-shipment" key={shipment.shopOrderId}>
            <div className="panel-heading">
              <h3>{shipment.shopName || `Shop shipment ${index + 1}`}</h3>
              <span className="status-pill">
                {orderStates[shipment.status] || "Unknown"}
              </span>
            </div>
            {shipment.branchName && (
              <p>
                Dispatch: {shipment.branchName}
                {shipment.dispatchAddress
                  ? ` · ${shipment.dispatchAddress}`
                  : ""}
              </p>
            )}
            <p>
              Delivery: {dateOnly(shipment.deliveryDate)}
              {shipment.startsAt &&
                ` · ${shipment.startsAt.slice(0, 5)}–${shipment.endsAt?.slice(0, 5)}`}
            </p>
            <div className="table-scroll">
              <table className="invoice-table">
                <caption className="sr-only">
                  Items in {shipment.shopName || `shipment ${index + 1}`}
                </caption>
                <thead>
                  <tr>
                    <th>Item</th>
                    <th>Quantity</th>
                    <th>Unit price</th>
                    <th>Line total</th>
                  </tr>
                </thead>
                <tbody>
                  {shipment.items.map((item) => (
                    <tr key={item.id}>
                      <td>
                        {item.productName}
                        <small>{item.unitName}</small>
                      </td>
                      <td>{item.quantity}</td>
                      <td>{money(item.unitPrice, currency)}</td>
                      <td>{money(item.lineTotal, currency)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <p>
              Items {money(shipment.subtotal, currency)} · Delivery{" "}
              {money(shipment.deliveryFee, currency)}
              {shipment.discountAmount != null &&
                ` · Discount −${money(shipment.discountAmount, currency)}`}
              {shipment.grandTotal != null && (
                <strong>
                  {" "}
                  · Shipment total {money(shipment.grandTotal, currency)}
                </strong>
              )}
            </p>
            <ShipmentTrackingView tracking={shipment.tracking} />
            <TaxShipmentDetails tax={shipment.tax} currency={currency} />
          </section>
        ))}
        <dl className="amount-breakdown invoice-totals">
          <div>
            <dt>Items</dt>
            <dd>{money(invoice.totals.subtotal, currency)}</dd>
          </div>
          <div>
            <dt>Delivery</dt>
            <dd>{money(invoice.totals.deliveryFee, currency)}</dd>
          </div>
          <div>
            <dt>Discount {invoice.couponCode && `(${invoice.couponCode})`}</dt>
            <dd>−{money(invoice.totals.discountAmount, currency)}</dd>
          </div>
          <div className="amount-total">
            <dt>Grand total</dt>
            <dd>{money(invoice.totals.grandTotal, currency)}</dd>
          </div>
          <div>
            <dt>Amount paid</dt>
            <dd>{money(invoice.amountPaid, currency)}</dd>
          </div>
          <div>
            <dt>Refunded</dt>
            <dd>{money(invoice.amountRefunded, currency)}</dd>
          </div>
          <div>
            <dt>Amount due</dt>
            <dd>{money(invoice.amountDue, currency)}</dd>
          </div>
        </dl>
        <OrderRewardsSummary order={invoice.totals} />
        {invoice.payment && (
          <p>
            Payment:{" "}
            {invoice.payment.method === 1 ? "Razorpay" : "Cash on delivery"} ·{" "}
            {paymentStates[invoice.payment.status] || "Unknown"}
            {invoice.payment.gatewayReference && (
              <>
                <br />
                Reference: {invoice.payment.gatewayReference}
              </>
            )}
          </p>
        )}
        <TaxBreakdown tax={invoice.tax} currency={currency} />
      </div>
      <section className="order-timeline no-print">
        <h3>Order history</h3>
        {!invoice.timeline.length && (
          <p className="muted">No status changes recorded.</p>
        )}
        <ol>
          {invoice.timeline.map((entry) => (
            <li key={entry.id}>
              <strong>{orderStates[entry.status] || "Unknown"}</strong>
              <span>
                {entry.shopOrderId
                  ? invoice.shipments.find(
                      (shipment) => shipment.shopOrderId === entry.shopOrderId,
                    )?.shopName || "Shop shipment"
                  : "Whole order"}
              </span>
              <time dateTime={entry.createdOn}>
                {dateTime(entry.createdOn)}
              </time>
            </li>
          ))}
        </ol>
      </section>
    </div>
  );
}
