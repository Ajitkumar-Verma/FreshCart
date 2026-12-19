import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { routes } from "../../config/routes";
import { translate } from "../../translations";
import { dateTime, money } from "../../utils/format";
import { Button } from "../Button";
import { ProductImage } from "../catalog/ProductImage";
import { Skeleton } from "../Skeleton";
import { StatusChip } from "../StatusChip";
import { OrderStepper } from "./OrderStepper";
import { orderStatusLabel, orderTone, paymentStatusLabel, paymentTone } from "./orderStatus";

const shown = 3;

/** One order in the list: status chips, a stepper, its first items and the main actions. */
export function OrderCard({ order, onNavigate }) {
  const [detail, setDetail] = useState(null);
  useEffect(() => {
    let active = true;
    allApi.orders
      .get(order.id)
      .then(({ data }) => {
        if (active) setDetail(data);
      })
      .catch(() => {});
    return () => {
      active = false;
    };
  }, [order.id]);
  const items = detail?.shopOrders?.flatMap((shipment) => shipment.items || []) || [];
  const address = detail?.document?.deliveryAddress;
  const open = () => onNavigate(routes.orderDetailPrefix + order.id);
  return (
    <article className="card ord-card">
      <header className="ord-card__head">
        <div>
          <p className="ord-card__number">{translate("acct.ord.number", { number: order.orderNumber })}</p>
          <small className="muted">{translate("acct.ord.placed", { date: dateTime(order.createdOn) })}</small>
        </div>
        <div className="ord-card__chips">
          <StatusChip tone={orderTone[order.orderStatus] || "neutral"}>{orderStatusLabel(order.orderStatus)}</StatusChip>
          <StatusChip tone={paymentTone[order.paymentStatus] || "neutral"} dot={false}>{paymentStatusLabel(order.paymentStatus)}</StatusChip>
        </div>
      </header>
      <OrderStepper status={order.orderStatus} />
      <div className="ord-card__items">
        {!detail && <Skeleton height={56} radius="12px" />}
        {items.slice(0, shown).map((item) => (
          <div key={item.id} className="ord-line">
            <button
              type="button"
              className="media-link ord-line__image"
              disabled={!item.productId}
              onClick={() => onNavigate(routes.productPagePrefix + item.productId)}
              aria-label={translate("catalog.viewProduct", { name: item.productName })}
            >
              <ProductImage src={item.imageUrl} name={item.productName} />
            </button>
            <div>
              <strong>{item.productName}</strong>
              <small className="muted">{item.quantity} {item.unitName} · {money(item.lineTotal, order.currencyCode)}</small>
            </div>
          </div>
        ))}
        {items.length > shown && (
          <button type="button" className="text-button" onClick={open}>
            {translate("acct.ord.more", { count: items.length - shown })}
          </button>
        )}
      </div>
      <footer className="ord-card__foot">
        <dl>
          <div><dt>{translate("acct.ord.total")}</dt><dd>{money(order.grandTotal, order.currencyCode)}</dd></div>
          <div><dt>{translate("acct.ord.shipTo")}</dt><dd>{address?.recipientName || translate("acct.ord.recorded")}</dd></div>
        </dl>
        <div className="workflow-actions">
          <Button onClick={open}>{translate("acct.ord.trackManage")}</Button>
          <Button variant="secondary" onClick={() => onNavigate(routes.invoicePrefix + order.id)}>{translate("acct.ord.invoice")}</Button>
          <Button variant="ghost" onClick={() => onNavigate(routes.orderSummaryPrefix + order.id)}>{translate("acct.ord.print")}</Button>
        </div>
      </footer>
    </article>
  );
}
