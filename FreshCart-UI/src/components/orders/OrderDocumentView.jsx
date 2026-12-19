import { Fragment } from "react";
import { Alert } from "../Alert";
import { Button } from "../Button";
import { Icon } from "../Icon";
import { StatusChip } from "../StatusChip";
import { InvoiceRevisionHistory } from "./InvoiceRevisionHistory";
import { ShipmentTrackingView } from "./ShipmentTracking";
import { orderStatusLabel, orderTone, paymentStatusLabel, paymentTone } from "./orderStatus";
import { useInvoiceActions } from "../../hooks/useInvoiceActions";
import { translate } from "../../translations";
import { dateOnly, dateTime, money } from "../../utils/format";
import { discountParts, gstSummary, isTaxInvoice, shipmentColumns, shipmentRows } from "../../utils/invoiceLines";

const stateText = (name, code) => (name ? `${name} (${code})` : code);

/** One label and value in the facts grid. */
function Fact({ label, children }) {
  return (
    <div className="invoice-fact">
      <dt>{label}</dt>
      <dd>{children}</dd>
    </div>
  );
}

/** Seller block of a shop order: dispatch branch, delivery slot and, when recorded, GSTIN, seller state and place of supply. */
function ShopDetails({ shipment }) {
  const tax = shipment.tax;
  const slot = shipment.startsAt ? `${shipment.startsAt.slice(0, 5)}–${shipment.endsAt?.slice(0, 5) || ""}` : "";
  return (
    <dl className="invoice-shop__details">
      {shipment.branchName && (
        <Fact label={translate("inv.dispatch")}>
          {[shipment.branchName, shipment.dispatchAddress].filter(Boolean).join(", ")}
        </Fact>
      )}
      {shipment.deliveryDate && (
        <Fact label={translate("inv.delivery")}>
          {dateOnly(shipment.deliveryDate)}
          {slot && `, ${slot}`}
        </Fact>
      )}
      {tax?.gstin && <Fact label={translate("inv.gstin")}>{tax.gstin}</Fact>}
      {tax?.sellerStateCode && <Fact label={translate("inv.sellerState")}>{stateText(tax.sellerStateName, tax.sellerStateCode)}</Fact>}
      {tax?.supplyStateCode && <Fact label={translate("inv.supply")}>{stateText(tax.supplyStateName, tax.supplyStateCode)}</Fact>}
    </dl>
  );
}

/** Line-item table of a shop order; each row becomes a card on phones. */
function ItemsTable({ shipment, currency, name }) {
  const rows = shipmentRows(shipment, translate("inv.deliveryCharges"));
  const columns = shipmentColumns(shipment, rows);
  const dash = "–";
  const showTotal = columns.tax;
  return (
    <div className="invoice-table-wrap">
      <table className="invoice-table">
        <caption className="sr-only">{translate("acct.invoice.itemsIn", { name })}</caption>
        <thead>
          <tr>
            <th scope="col">#</th>
            <th scope="col">{translate("inv.col.item")}</th>
            <th scope="col" className="num">{translate("inv.col.qty")}</th>
            <th scope="col" className="num">{translate("inv.col.rate")}</th>
            {columns.discount && <th scope="col" className="num">{translate("inv.col.amount")}</th>}
            {columns.discount && <th scope="col" className="num">{translate("inv.col.discount")}</th>}
            {columns.tax && <th scope="col" className="num">{translate("inv.col.taxable")}</th>}
            {columns.tax && <th scope="col" className="num">{translate("inv.col.gstRate")}</th>}
            {columns.tax && <th scope="col" className="num">{translate("inv.col.gst")}</th>}
            <th scope="col" className="num">{showTotal ? translate("inv.col.total") : translate("inv.col.amount")}</th>
          </tr>
        </thead>
        <tbody>
          {rows.map((row, index) => (
            <tr key={row.key}>
              <td className="invoice-table__number">{index + 1}</td>
              <th scope="row" className="invoice-table__item">
                <strong>{row.name}</strong>
                {row.detail && <small>{row.detail}</small>}
              </th>
              <td data-label={translate("inv.col.qty")} className="num">{row.quantity ?? dash}</td>
              <td data-label={translate("inv.col.rate")} className="num">{row.rate == null ? dash : money(row.rate, currency)}</td>
              {columns.discount && <td data-label={translate("inv.col.amount")} className="num">{money(row.amount, currency)}</td>}
              {columns.discount && <td data-label={translate("inv.col.discount")} className="num">{row.discount > 0 ? `−${money(row.discount, currency)}` : dash}</td>}
              {columns.tax && <td data-label={translate("inv.col.taxable")} className="num">{row.taxable == null ? dash : money(row.taxable, currency)}</td>}
              {columns.tax && <td data-label={translate("inv.col.gstRate")} className="num">{row.gstRate == null ? dash : `${row.gstRate}%`}</td>}
              {columns.tax && <td data-label={translate("inv.col.gst")} className="num">{row.gst == null ? dash : money(row.gst, currency)}</td>}
              <td data-label={showTotal ? translate("inv.col.total") : translate("inv.col.amount")} className="num invoice-table__total">{money(row.total, currency)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

/** GST summary of a shop order: taxable value and tax per rate. */
function GstSummary({ shipment, currency }) {
  const summary = gstSummary(shipment);
  if (!summary) return null;
  const cell = (label, value) => <td data-label={label} className="num">{money(value, currency)}</td>;
  const row = (entry, key, strong) => (
    <tr key={key} className={strong ? "is-total" : undefined}>
      <th scope="row">{strong ? translate("inv.col.total") : entry.label}</th>
      {cell(translate("inv.col.taxable"), entry.taxable)}
      {summary.showCentral && cell(translate("inv.col.cgst"), entry.cgst)}
      {summary.showCentral && cell(translate("inv.col.sgst"), entry.sgst)}
      {summary.showIgst && cell(translate("inv.col.igst"), entry.igst)}
      {cell(translate("inv.col.totalGst"), entry.tax)}
    </tr>
  );
  return (
    <div className="invoice-gst">
      <h4>{translate("inv.gstSummary")}</h4>
      <table className="invoice-table invoice-table--summary">
        <thead>
          <tr>
            <th scope="col">{translate("inv.col.gstRate")}</th>
            <th scope="col" className="num">{translate("inv.col.taxable")}</th>
            {summary.showCentral && <th scope="col" className="num">{translate("inv.col.cgst")}</th>}
            {summary.showCentral && <th scope="col" className="num">{translate("inv.col.sgst")}</th>}
            {summary.showIgst && <th scope="col" className="num">{translate("inv.col.igst")}</th>}
            <th scope="col" className="num">{translate("inv.col.totalGst")}</th>
          </tr>
        </thead>
        <tbody>
          {summary.rows.map((entry) => row(entry, entry.rate, false))}
          {row(summary.total, "total", true)}
        </tbody>
      </table>
      {!summary.complete && <p className="invoice-note invoice-note--warning">{translate("inv.taxIncomplete")}</p>}
    </div>
  );
}

/** Per-shop section: seller details, items, GST summary and, for several shops, the shop total. */
function ShopSection({ document, shipment, number, currency }) {
  const name = shipment.shopName || translate("inv.shop", { number });
  const discount = shipment.tax ? 0 : Number(shipment.discountAmount || 0);
  const shopTotal = shipment.grandTotal ?? Number(shipment.subtotal) + Number(shipment.deliveryFee) - Number(shipment.discountAmount || 0);
  return (
    <section className="invoice-shop" aria-label={name}>
      <header className="invoice-shop__head">
        <h3>
          <small>{translate("inv.soldBy")}</small> {name}
        </h3>
        <StatusChip tone={orderTone[shipment.status] || "neutral"}>{orderStatusLabel(shipment.status)}</StatusChip>
      </header>
      <ShopDetails shipment={shipment} />
      <ItemsTable shipment={shipment} currency={currency} name={name} />
      {document.shipments.length > 1 && (
        <dl className="invoice-shop__total">
          {discount > 0 && (
            <div>
              <dt>{translate("inv.discount")}</dt>
              <dd>−{money(discount, currency)}</dd>
            </div>
          )}
          <div className="is-strong">
            <dt>{translate("inv.shopTotal")}</dt>
            <dd>{money(shopTotal, currency)}</dd>
          </div>
        </dl>
      )}
      <GstSummary shipment={shipment} currency={currency} />
      {shipment.status === 6 && <p className="invoice-note invoice-note--danger">{translate("inv.shopCancelled")}</p>}
      <div className="no-print">
        <ShipmentTrackingView tracking={shipment.tracking} />
      </div>
    </section>
  );
}

/** Payment details and the order summary with the grand total. */
function TotalsBlock({ invoice, currency }) {
  const { rewards, coupon } = discountParts(invoice);
  const credit = Math.max(0, invoice.amountPaid - invoice.amountRefunded - invoice.totals.grandTotal);
  const payment = invoice.payment;
  return (
    <div className="invoice-totals-grid">
      <section className="invoice-card" aria-labelledby="invoice-payment-title">
        <h3 id="invoice-payment-title">{translate("inv.paymentDetails")}</h3>
        <dl className="invoice-lines">
          {payment && (
            <>
              <div><dt>{translate("inv.paymentMethod")}</dt><dd>{translate(payment.method === 1 ? "acct.ord.razorpay" : "acct.ord.cash")}</dd></div>
              <div><dt>{translate("inv.paymentStatus")}</dt><dd>{paymentStatusLabel(payment.status)}</dd></div>
              {payment.gatewayReference && <div><dt>{translate("inv.reference")}</dt><dd className="invoice-wrap">{payment.gatewayReference}</dd></div>}
            </>
          )}
          <div><dt>{translate("inv.paid")}</dt><dd>{money(invoice.amountPaid, currency)}</dd></div>
          {invoice.amountRefunded > 0 && <div><dt>{translate("inv.refunded")}</dt><dd>{money(invoice.amountRefunded, currency)}</dd></div>}
          {credit > 0 ? (
            <div className="is-strong"><dt>{translate("inv.credit")}</dt><dd>{money(credit, currency)}</dd></div>
          ) : (
            <div className="is-strong"><dt>{translate("inv.due")}</dt><dd className={invoice.amountDue > 0 ? "is-due" : undefined}>{money(invoice.amountDue, currency)}</dd></div>
          )}
        </dl>
      </section>
      <section className="invoice-card invoice-card--summary" aria-labelledby="invoice-summary-title">
        <h3 id="invoice-summary-title">{translate("inv.summary")}</h3>
        <dl className="invoice-lines">
          <div><dt>{translate("inv.subtotal")}</dt><dd>{money(invoice.totals.subtotal, currency)}</dd></div>
          <div><dt>{translate("inv.deliveryFee")}</dt><dd>{money(invoice.totals.deliveryFee, currency)}</dd></div>
          {coupon > 0 && (
            <div>
              <dt>{invoice.couponCode ? translate("inv.discountCoupon", { code: invoice.couponCode }) : translate("inv.discount")}</dt>
              <dd>−{money(coupon, currency)}</dd>
            </div>
          )}
          {rewards > 0 && (
            <div>
              <dt>{translate("inv.rewards", { points: invoice.totals.rewardsRedeemed })}</dt>
              <dd>−{money(rewards, currency)}</dd>
            </div>
          )}
          <div className="invoice-grand">
            <dt>{translate("inv.grandTotal")}</dt>
            <dd>{money(invoice.totals.grandTotal, currency)}</dd>
          </div>
          {invoice.tax?.taxAmount > 0 && (
            <div className="is-muted"><dt>{translate("inv.gstIncluded")}</dt><dd>{money(invoice.tax.taxAmount, currency)}</dd></div>
          )}
        </dl>
      </section>
    </div>
  );
}

/**
 * The invoice as a document: header, facts, parties, per-shop sections, totals and notes.
 * With showActions (default) it carries its own Download PDF and Print buttons; the invoice page passes false and uses its sticky bar.
 */
export function OrderDocumentView({ document: invoice, showActions = true }) {
  const { download, print, downloading } = useInvoiceActions(invoice.orderId, invoice.documentNumber);
  const currency = invoice.totals.currencyCode;
  const address = invoice.deliveryAddress;
  const taxInvoice = isTaxInvoice(invoice);
  const title = translate(taxInvoice ? "inv.taxInvoice" : "inv.invoice");
  return (
    <div className="purchase-document">
      {showActions && (
        <div className="workflow-actions no-print">
          <Button icon="download" loading={downloading} onClick={download}>
            {downloading ? translate("inv.downloading") : translate("inv.download")}
          </Button>
          <Button variant="secondary" onClick={print}>
            {translate("inv.print")}
          </Button>
        </div>
      )}
      <article className="invoice-sheet" aria-label={title}>
        <header className="invoice-sheet__head">
          <div className="invoice-brand">
            <span className="invoice-brand__mark" aria-hidden="true">
              <Icon name="leaf" size={22} />
            </span>
            <strong>FreshCart</strong>
          </div>
          <div className="invoice-sheet__title">
            <h2>{title}</h2>
            <StatusChip tone={orderTone[invoice.totals.orderStatus] || "neutral"}>{orderStatusLabel(invoice.totals.orderStatus)}</StatusChip>
          </div>
        </header>
        <dl className="invoice-facts">
          <Fact label={translate("inv.invoiceNo")}><span className="invoice-wrap">{invoice.documentNumber}</span></Fact>
          <Fact label={translate("inv.orderNo")}>{invoice.totals.orderNumber}</Fact>
          <Fact label={translate("inv.issued")}>{dateTime(invoice.issuedAtUtc)}</Fact>
          {invoice.payment && (
            <>
              <Fact label={translate("inv.paymentMethod")}>{translate(invoice.payment.method === 1 ? "acct.ord.razorpay" : "acct.ord.cash")}</Fact>
              <Fact label={translate("inv.paymentStatus")}>
                <StatusChip tone={paymentTone[invoice.payment.status] || "neutral"}>{paymentStatusLabel(invoice.payment.status)}</StatusChip>
              </Fact>
            </>
          )}
        </dl>
        <InvoiceRevisionHistory invoice={invoice} />
        {invoice.totals.orderStatus === 6 && <Alert type="error">{translate("inv.cancelled")}</Alert>}
        {invoice.amountRefunded > 0 && <Alert type="info">{translate("inv.refundedNote", { amount: money(invoice.amountRefunded, currency) })}</Alert>}
        {!invoice.historicalDetailsAvailable && <Alert type="warning">{translate("inv.historical")}</Alert>}
        {invoice.historicalDetailsAvailable && (
          <div className="invoice-parties">
            <section>
              <h3>{translate("inv.billedTo")}</h3>
              <p>
                <strong>{invoice.customerName}</strong>
                <br />
                {invoice.customerEmail}
                {address?.phone && (
                  <>
                    <br />
                    {translate("inv.phone")}: {address.phone}
                  </>
                )}
              </p>
            </section>
            {address && (
              <section>
                <h3>{translate("inv.deliveredTo")}</h3>
                <p>
                  <strong>{address.recipientName}</strong>
                  <br />
                  {address.addressLine}
                  <br />
                  {address.city} {address.postalCode}
                  {address.phone && (
                    <>
                      <br />
                      {translate("inv.phone")}: {address.phone}
                    </>
                  )}
                  {address.deliveryInstructions && (
                    <>
                      <br />
                      <small>{translate("inv.instructions")}: {address.deliveryInstructions}</small>
                    </>
                  )}
                </p>
              </section>
            )}
          </div>
        )}
        {invoice.shipments.map((shipment, index) => (
          <Fragment key={shipment.shopOrderId}>
            <ShopSection document={invoice} shipment={shipment} number={index + 1} currency={currency} />
          </Fragment>
        ))}
        <TotalsBlock invoice={invoice} currency={currency} />
        <footer className="invoice-sheet__foot">
          <p>{translate(invoice.tax ? "inv.taxIncluded" : "inv.taxMissing")}</p>
          <p>{translate("inv.computer")}</p>
        </footer>
      </article>
      <section className="order-timeline no-print">
        <h3>{translate("acct.invoice.history")}</h3>
        {!invoice.timeline.length && <p className="muted">{translate("acct.invoice.noHistory")}</p>}
        <ol>
          {invoice.timeline.map((entry) => (
            <li key={entry.id}>
              <strong>{orderStatusLabel(entry.status)}</strong>
              <span>
                {entry.shopOrderId
                  ? invoice.shipments.find((shipment) => shipment.shopOrderId === entry.shopOrderId)?.shopName || translate("acct.support.shipment")
                  : translate("acct.invoice.wholeOrder")}
              </span>
              <time dateTime={entry.createdOn}>{dateTime(entry.createdOn)}</time>
            </li>
          ))}
        </ol>
      </section>
    </div>
  );
}
