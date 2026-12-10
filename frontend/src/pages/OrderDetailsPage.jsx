import { useCallback, useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { OrderSummaryView } from "../components/orders/OrderSummaryView";
import { OrderShipmentCard } from "../components/orders/OrderShipmentCard";
import { OrderRequestForm } from "../components/orders/OrderRequestForm";
import { OrderReviews } from "../components/orders/OrderReviews";
import { Modal } from "../components/ui/Modal";
import { ConfirmDialog } from "../components/ui/ConfirmDialog";
import { OrderSupport } from "../features/Support";
import { CustomerReturns } from "../features/Returns";
import { RefundHistory } from "../features/RefundHistory";
import { continueOrderPayment } from "../features/paymentFlow";
import { routes } from "../constants/routes";
import { dateTime } from "../utils/format";
import { toast } from "../features/toast";
const titles = {
  support: "Order support",
  returns: "Returns & policy",
  refund: "Refund progress",
  dispute: "Open a dispute",
  review: "Review purchased products",
  tracking: "Shipment tracking",
};
export function OrderDetailsPage({ orderId, onNavigate, roles = [] }) {
  const [order, setOrder] = useState(null),
    [error, setError] = useState(""),
    [loading, setLoading] = useState(true),
    [action, setAction] = useState(""),
    [busy, setBusy] = useState(false),
    [revision, setRevision] = useState(0),
    [cancel, setCancel] = useState(false);
  const load = useCallback(async () => {
    try {
      const result = await allApi.orders.get(orderId);
      setOrder(result.data);
      setError("");
    } catch (exception) {
      setError(exception.message);
    } finally {
      setLoading(false);
    }
  }, [orderId]);
  useEffect(() => {
    window.addEventListener("freshcart:order-revised", load);
    return () => window.removeEventListener("freshcart:order-revised", load);
  }, [load]);
  useEffect(() => {
    let active = true;
    setLoading(true);
    allApi.orders
      .get(orderId)
      .then(({ data }) => {
        if (active) setOrder(data);
      })
      .catch((exception) => {
        if (active) setError(exception.message);
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, [orderId]);
  const act = async (operation, success) => {
    setBusy(true);
    try {
      const result = await operation();
      toast.success(success);
      await load();
      return result;
    } finally {
      setBusy(false);
    }
  };
  const refundable = Math.max(
    0,
    Number(order?.document?.amountPaid || 0) -
      Number(order?.document?.amountRefunded || 0),
  );
  return (
    <section className="section order-details-page">
      <div className="breadcrumb">
        <button
          className="text-button"
          onClick={() => onNavigate(routes.profile)}
        >
          Your account
        </button>
        <span>›</span>
        <button
          className="text-button"
          onClick={() => onNavigate(routes.orders)}
        >
          Your orders
        </button>
        <span>›</span>
        <span>Order details</span>
      </div>
      <h1>Order details</h1>
      {loading ? (
        <p role="status">Loading order…</p>
      ) : error ? (
        <div className="empty-state">
          <p>{error}</p>
          <button onClick={load}>Try again</button>
        </div>
      ) : (
        order && (
          <>
            <div className="order-details-heading">
              <p>
                Order placed {dateTime(order.createdOn)}{" "}
                <span>Order number {order.orderNumber}</span>
              </p>
              <div className="workflow-actions">
                <button
                  className="text-button"
                  onClick={() => onNavigate(routes.invoicePrefix + order.id)}
                >
                  Invoice / PDF
                </button>
                <button
                  className="text-button"
                  onClick={() =>
                    onNavigate(routes.orderSummaryPrefix + order.id)
                  }
                >
                  Print order summary
                </button>
              </div>
            </div>
            <OrderSummaryView order={order} />
            <div className="order-quick-actions no-print">
              <button
                className="button button--purchase"
                disabled={busy}
                onClick={() =>
                  act(() => allApi.orders.reorder(order.id), "")
                    .then(() => onNavigate(routes.cart))
                    .catch(() => {})
                }
              >
                Buy it again
              </button>
              {order.paymentMethod === 1 &&
                order.paymentStatus === 0 &&
                order.orderStatus <= 1 && (
                  <button
                    className="button button--primary"
                    disabled={busy}
                    onClick={() =>
                      act(
                        () =>
                          continueOrderPayment(order.id, {
                            onPaid: load,
                            onDismiss: () =>
                              toast.show(
                                "Payment window closed. Your order is saved.",
                              ),
                            onError: (message) => toast.error(message),
                          }),
                        "Payment status checked.",
                      ).catch(() => {})
                    }
                  >
                    Continue payment
                  </button>
                )}
              {order.orderStatus <= 1 && (
                <button
                  className="button button--secondary"
                  onClick={() => setCancel(true)}
                >
                  Request cancellation
                </button>
              )}
              <button
                className="button button--secondary"
                onClick={() => setAction("support")}
              >
                Get help
              </button>
              <button
                className="button button--secondary"
                onClick={() => setAction("returns")}
              >
                Returns
              </button>
              <button
                className="button button--secondary"
                onClick={() => setAction("refund")}
              >
                Refund progress
              </button>
              {order.orderStatus === 5 && (
                <>
                  <button
                    className="button button--secondary"
                    onClick={() => setAction("review")}
                  >
                    Write a review
                  </button>
                  <button
                    className="button button--secondary"
                    onClick={() => setAction("dispute")}
                  >
                    Open a dispute
                  </button>
                </>
              )}
            </div>
            {order.shopOrders.map((shipment) => (
              <OrderShipmentCard
                key={shipment.id}
                shipment={shipment}
                snapshot={order.document?.shipments.find(
                  (entry) => entry.shopOrderId === shipment.id,
                )}
                currency={order.currencyCode}
                onNavigate={onNavigate}
                onAction={setAction}
              />
            ))}
            {action && (
              <Modal wide title={titles[action]} onClose={() => setAction("")}>
                {action === "support" && (
                  <OrderSupport
                    orderId={order.id}
                    shipments={order.document?.shipments || []}
                  />
                )}
                {action === "returns" && (
                  <CustomerReturns
                    orderId={order.id}
                    currency={order.currencyCode}
                  />
                )}
                {action === "refund" && (
                  <>
                    <RefundHistory
                      orderId={order.id}
                      currency={order.currencyCode}
                      revision={revision}
                    />
                    {[1, 4].includes(order.paymentStatus) && refundable > 0 && (
                      <OrderRequestForm
                        orderId={order.id}
                        kind="refund"
                        maximum={refundable}
                        onSaved={async () => {
                          setRevision((value) => value + 1);
                          await load();
                        }}
                      />
                    )}
                  </>
                )}
                {action === "dispute" && (
                  <OrderRequestForm
                    orderId={order.id}
                    kind="dispute"
                    onSaved={() => setAction("")}
                  />
                )}
                {action === "review" && <OrderReviews order={order} />}
                {action === "tracking" &&
                  order.shopOrders.map((shipment) => (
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
              </Modal>
            )}
            {cancel && (
              <ConfirmDialog
                title="Cancel this order?"
                message="Your order can be cancelled before fulfillment starts. Refunds, when applicable, follow the recorded payment workflow."
                onClose={() => setCancel(false)}
                onConfirm={() =>
                  act(() => allApi.orders.cancel(order.id), "Order cancelled.")
                }
              />
            )}
          </>
        )
      )}
    </section>
  );
}
