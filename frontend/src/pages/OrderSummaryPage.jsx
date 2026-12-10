import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { OrderSummaryView } from "../components/orders/OrderSummaryView";
import { OrderShipmentCard } from "../components/orders/OrderShipmentCard";
import { routes } from "../constants/routes";
import { dateTime } from "../utils/format";
export function OrderSummaryPage({ orderId, onNavigate }) {
  const [order, setOrder] = useState(null),
    [error, setError] = useState("");
  useEffect(() => {
    let active = true;
    allApi.orders
      .get(orderId)
      .then(({ data }) => {
        if (active) setOrder(data);
      })
      .catch((exception) => {
        if (active) setError(exception.message);
      });
    return () => {
      active = false;
    };
  }, [orderId]);
  return (
    <section className="section order-print-page print-invoice">
      <button
        className="text-button no-print"
        onClick={() => onNavigate(routes.orderDetailPrefix + orderId)}
      >
        ← Back to order
      </button>
      <div className="section-heading">
        <h1>Order summary</h1>
        <button
          className="button button--purchase no-print"
          disabled={!order}
          onClick={() => window.print()}
        >
          Print / Save as PDF
        </button>
      </div>
      {error && <p role="alert">{error}</p>}
      {order ? (
        <>
          <p>
            Order placed {dateTime(order.createdOn)} · Order number{" "}
            {order.orderNumber}
          </p>
          <OrderSummaryView order={order} />
          {order.shopOrders.map((shipment) => (
            <OrderShipmentCard
              key={shipment.id}
              shipment={shipment}
              snapshot={order.document?.shipments.find(
                (entry) => entry.shopOrderId === shipment.id,
              )}
              currency={order.currencyCode}
              onNavigate={onNavigate}
            />
          ))}
        </>
      ) : (
        !error && <p role="status">Loading summary…</p>
      )}
    </section>
  );
}
