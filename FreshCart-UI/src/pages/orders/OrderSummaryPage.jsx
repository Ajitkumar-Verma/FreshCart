import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { Icon } from "../../components/Icon";
import { Skeleton } from "../../components/Skeleton";
import { OrderShipmentCard } from "../../components/orders/OrderShipmentCard";
import { OrderSummaryView } from "../../components/orders/OrderSummaryView";
import { routes } from "../../config/routes";
import { useResource } from "../../hooks/useResource";
import { translate } from "../../translations";
import { dateTime } from "../../utils/format";

export function OrderSummaryPage({ orderId, onNavigate }) {
  const resource = useResource(`/api/orders/${orderId}`);
  const order = resource.data;
  return (
    <section className="section ord-page order-print-page print-invoice">
      <nav className="breadcrumb no-print" aria-label={translate("acct.ord.breadcrumb")}>
        <button type="button" className="text-button" onClick={() => onNavigate(routes.orderDetailPrefix + orderId)}>
          <Icon name="arrowLeft" size={16} /> {translate("acct.ord.back")}
        </button>
      </nav>
      <header className="acct-head">
        <div className="acct-head__text">
          <p className="eyebrow">{translate("acct.ord.details")}</p>
          <h1>{translate("acct.ord.summaryPage")}</h1>
          {order && (
            <p className="muted">
              {translate("acct.ord.placed", { date: dateTime(order.createdOn) })} · {translate("acct.ord.number", { number: order.orderNumber })}
            </p>
          )}
        </div>
        <div className="acct-head__actions no-print">
          <Button variant="purchase" icon="receipt" disabled={!order} onClick={() => window.print()}>{translate("acct.invoice.print")}</Button>
        </div>
      </header>
      {resource.error && !order && <Alert type="error">{resource.error.message}</Alert>}
      {!order && !resource.error && <Skeleton height={240} radius="18px" />}
      {order && (
        <>
          <OrderSummaryView order={order} />
          {order.shopOrders.map((shipment) => (
            <OrderShipmentCard
              key={shipment.id}
              shipment={shipment}
              snapshot={order.document?.shipments.find((entry) => entry.shopOrderId === shipment.id)}
              currency={order.currencyCode}
              onNavigate={onNavigate}
            />
          ))}
        </>
      )}
    </section>
  );
}
