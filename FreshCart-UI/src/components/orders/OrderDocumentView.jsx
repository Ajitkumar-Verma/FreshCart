import { OrderRewardsSummary } from "./OrderRewardsSummary";
import { ShipmentTrackingView } from "./ShipmentTracking";
import { InvoiceRevisionHistory } from "./InvoiceRevisionHistory";
import { TaxBreakdown, TaxShipmentDetails } from "./TaxBreakdown";
import { useEffect, useRef, useState } from "react";
import { allApi } from "../../api/allApi";
import { Button } from "../Button";
import { translate } from "../../translations";
import { StatusChip } from "../StatusChip";
import { orderStatusLabel, orderTone, paymentStatusLabel } from "./orderStatus";
import { dateOnly, dateTime, downloadBlob, money } from "../../utils/format";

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
          {downloading ? translate("acct.invoice.downloading") : translate("acct.invoice.download")}
        </Button>
        <Button variant="secondary" onClick={print}>
          {translate("acct.invoice.print")}
        </Button>
      </div>
      {error && (
        <p className="field__error no-print" role="alert">
          {error}
        </p>
      )}
      <div ref={printRef} className="invoice-content">
        <h2>{translate("acct.invoice.heading")}</h2>
        <p>
          <strong>{invoice.totals.orderNumber}</strong>
          <br />
          <small>
            {invoice.documentNumber}
            <br />
            {translate("acct.invoice.issued", { date: dateTime(invoice.issuedAtUtc) })}
          </small>
        </p>
        <InvoiceRevisionHistory invoice={invoice} />
        {!invoice.historicalDetailsAvailable && (
          <p className="alert">{translate("acct.invoice.historical")}</p>
        )}
        {invoice.historicalDetailsAvailable && (
          <div className="invoice-addresses">
            <div>
              <h3>{translate("acct.invoice.purchaser")}</h3>
              <p>
                {invoice.customerName}
                <br />
                {invoice.customerEmail}
              </p>
            </div>
            {address && (
              <div>
                <h3>{translate("acct.invoice.deliverTo")}</h3>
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
              <h3>{shipment.shopName || translate("acct.invoice.shipmentN", { number: index + 1 })}</h3>
              <StatusChip tone={orderTone[shipment.status] || "neutral"}>{orderStatusLabel(shipment.status)}</StatusChip>
            </div>
            {shipment.branchName && (
              <p>
                {translate("acct.invoice.dispatch")}: {shipment.branchName}
                {shipment.dispatchAddress
                  ? ` · ${shipment.dispatchAddress}`
                  : ""}
              </p>
            )}
            <p>
              {translate("acct.ord.delivery")}: {dateOnly(shipment.deliveryDate)}
              {shipment.startsAt &&
                ` · ${shipment.startsAt.slice(0, 5)}–${shipment.endsAt?.slice(0, 5)}`}
            </p>
            <div className="table-scroll">
              <table className="invoice-table">
                <caption className="sr-only">
                  {translate("acct.invoice.itemsIn", { name: shipment.shopName || translate("acct.invoice.shipmentN", { number: index + 1 }) })}
                </caption>
                <thead>
                  <tr>
                    <th>{translate("acct.invoice.item")}</th>
                    <th>{translate("acct.invoice.quantity")}</th>
                    <th>{translate("acct.invoice.unitPrice")}</th>
                    <th>{translate("acct.invoice.lineTotal")}</th>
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
              {translate("acct.ord.items")} {money(shipment.subtotal, currency)} · {translate("acct.ord.delivery")}{" "}
              {money(shipment.deliveryFee, currency)}
              {shipment.discountAmount != null &&
                ` · ${translate("acct.ord.discount")} −${money(shipment.discountAmount, currency)}`}
              {shipment.grandTotal != null && (
                <strong>
                  {" "}
                  · {translate("acct.invoice.shipmentTotal")} {money(shipment.grandTotal, currency)}
                </strong>
              )}
            </p>
            <ShipmentTrackingView tracking={shipment.tracking} />
            <TaxShipmentDetails tax={shipment.tax} currency={currency} />
          </section>
        ))}
        <dl className="amount-breakdown invoice-totals">
          <div>
            <dt>{translate("acct.ord.items")}</dt>
            <dd>{money(invoice.totals.subtotal, currency)}</dd>
          </div>
          <div>
            <dt>{translate("acct.ord.delivery")}</dt>
            <dd>{money(invoice.totals.deliveryFee, currency)}</dd>
          </div>
          <div>
            <dt>{translate("acct.ord.discount")} {invoice.couponCode && `(${invoice.couponCode})`}</dt>
            <dd>−{money(invoice.totals.discountAmount, currency)}</dd>
          </div>
          <div className="amount-total">
            <dt>{translate("acct.ord.grandTotal")}</dt>
            <dd>{money(invoice.totals.grandTotal, currency)}</dd>
          </div>
          <div>
            <dt>{translate("acct.invoice.amountPaid")}</dt>
            <dd>{money(invoice.amountPaid, currency)}</dd>
          </div>
          <div>
            <dt>{translate("acct.invoice.refunded")}</dt>
            <dd>{money(invoice.amountRefunded, currency)}</dd>
          </div>
          <div>
            <dt>{translate("acct.invoice.amountDue")}</dt>
            <dd>{money(invoice.amountDue, currency)}</dd>
          </div>
        </dl>
        <OrderRewardsSummary order={invoice.totals} />
        {invoice.payment && (
          <p>
            {translate("acct.ord.payment")}:{" "}
            {translate(invoice.payment.method === 1 ? "acct.ord.razorpay" : "acct.ord.cash")} ·{" "}
            {paymentStatusLabel(invoice.payment.status)}
            {invoice.payment.gatewayReference && (
              <>
                <br />
                {translate("acct.invoice.reference")}: {invoice.payment.gatewayReference}
              </>
            )}
          </p>
        )}
        <TaxBreakdown tax={invoice.tax} currency={currency} />
      </div>
      <section className="order-timeline no-print">
        <h3>{translate("acct.invoice.history")}</h3>
        {!invoice.timeline.length && (
          <p className="muted">{translate("acct.invoice.noHistory")}</p>
        )}
        <ol>
          {invoice.timeline.map((entry) => (
            <li key={entry.id}>
              <strong>{orderStatusLabel(entry.status)}</strong>
              <span>
                {entry.shopOrderId
                  ? invoice.shipments.find(
                      (shipment) => shipment.shopOrderId === entry.shopOrderId,
                    )?.shopName || translate("acct.support.shipment")
                  : translate("acct.invoice.wholeOrder")}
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
