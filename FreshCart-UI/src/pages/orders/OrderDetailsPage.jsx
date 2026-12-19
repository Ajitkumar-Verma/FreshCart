import { useCallback, useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { ConfirmDialog } from "../../components/ConfirmDialog";
import { EmptyState } from "../../components/EmptyState";
import { Icon } from "../../components/Icon";
import { Modal } from "../../components/Modal";
import { Skeleton } from "../../components/Skeleton";
import { StatusChip } from "../../components/StatusChip";
import { OrderReviews } from "../../components/orders/OrderReviews";
import { OrderShipmentCard } from "../../components/orders/OrderShipmentCard";
import { OrderStepper } from "../../components/orders/OrderStepper";
import { OrderSummaryView } from "../../components/orders/OrderSummaryView";
import { RefundHistory } from "../../components/orders/RefundHistory";
import { CustomerReturns } from "../../components/orders/Returns";
import { OrderSupport } from "../../components/orders/Support";
import { orderStatusLabel, orderTone, paymentStatusLabel, paymentTone } from "../../components/orders/orderStatus";
import { routes } from "../../config/routes";
import { OrderRequestForm } from "../../forms/OrderRequestForm";
import { QualityIssueForm } from "../../forms/QualityIssueForm";
import { useResource } from "../../hooks/useResource";
import { translate } from "../../translations";
import { dateTime } from "../../utils/format";
import { continueOrderPayment } from "../../utils/paymentFlow";
import { toast } from "../../utils/toast";

const helpTiles = [
  ["support", "inbox", false],
  ["returns", "package", false],
  ["refund", "receipt", false],
  ["quality", "alert", false],
  ["review", "star", true],
  ["dispute", "shield", true],
];

export function OrderDetailsPage({ orderId, onNavigate }) {
  const resource = useResource(`/api/orders/${orderId}`);
  const order = resource.data;
  const [action, setAction] = useState(""),
    [busy, setBusy] = useState(false),
    [revision, setRevision] = useState(0),
    [cancel, setCancel] = useState(false);
  const { refresh } = resource;

  useEffect(() => {
    window.addEventListener("freshcart:order-revised", refresh);
    return () => window.removeEventListener("freshcart:order-revised", refresh);
  }, [refresh]);

  const act = useCallback(
    async (operation, success) => {
      setBusy(true);
      try {
        const result = await operation();
        toast.success(success);
        refresh();
        return result;
      } finally {
        setBusy(false);
      }
    },
    [refresh],
  );
  const refundable = Math.max(0, Number(order?.document?.amountPaid || 0) - Number(order?.document?.amountRefunded || 0));
  const snapshotOf = (shipment) => order.document?.shipments.find((entry) => entry.shopOrderId === shipment.id);
  const canRefund = order && [1, 4].includes(order.paymentStatus) && refundable > 0;
  const close = () => setAction("");

  return (
    <section className="section ord-page ord-details">
      <nav className="breadcrumb no-print" aria-label={translate("acct.ord.breadcrumb")}>
        <button type="button" className="text-button" onClick={() => onNavigate(routes.orders)}>
          <Icon name="arrowLeft" size={16} /> {translate("nav.orders")}
        </button>
      </nav>

      {resource.loading && !order && (
        <div className="stack" aria-busy="true">
          <Skeleton height={90} radius="18px" />
          <Skeleton height={80} radius="18px" />
          <Skeleton height={220} radius="18px" />
        </div>
      )}
      {resource.error && !order && <Alert type="error">{resource.error.message}</Alert>}

      {order && (
        <>
          <header className="acct-head ord-details__head">
            <div className="acct-head__text">
              <p className="eyebrow">{translate("acct.ord.details")}</p>
              <h1>{translate("acct.ord.number", { number: order.orderNumber })}</h1>
              <p className="muted">{translate("acct.ord.placed", { date: dateTime(order.createdOn) })}</p>
              <p className="row">
                <StatusChip tone={orderTone[order.orderStatus] || "neutral"}>{orderStatusLabel(order.orderStatus)}</StatusChip>
                <StatusChip tone={paymentTone[order.paymentStatus] || "neutral"} dot={false}>{paymentStatusLabel(order.paymentStatus)}</StatusChip>
              </p>
            </div>
            <div className="acct-head__actions no-print">
              <Button variant="secondary" icon="receipt" onClick={() => onNavigate(routes.invoicePrefix + order.id)}>{translate("acct.ord.invoice")}</Button>
              <Button variant="ghost" onClick={() => onNavigate(routes.orderSummaryPrefix + order.id)}>{translate("acct.ord.print")}</Button>
            </div>
          </header>

          <section className="card ord-progress" aria-label={translate("acct.ord.progress")}>
            <OrderStepper status={order.orderStatus} />
          </section>

          <div className="ord-actions no-print">
            <Button
              variant="purchase"
              icon="cart"
              disabled={busy}
              onClick={() =>
                act(() => allApi.orders.reorder(order.id), "")
                  .then(() => onNavigate(routes.cart))
                  .catch(() => {})
              }
            >
              {translate("acct.ord.buyAgain")}
            </Button>
            {order.paymentMethod === 1 && order.paymentStatus === 0 && order.orderStatus <= 1 && (
              <Button
                icon="receipt"
                disabled={busy}
                onClick={() =>
                  act(
                    () =>
                      continueOrderPayment(order.id, {
                        onPaid: refresh,
                        onDismiss: () => toast.show(translate("acct.ord.paymentClosed")),
                        onError: (message) => toast.error(message),
                      }),
                    translate("acct.ord.paymentChecked"),
                  ).catch(() => {})
                }
              >
                {translate("acct.ord.continuePayment")}
              </Button>
            )}
            {order.orderStatus <= 1 && (
              <Button variant="secondary" className="danger-text" onClick={() => setCancel(true)}>
                {translate("acct.ord.cancel")}
              </Button>
            )}
          </div>

          <OrderSummaryView order={order} />

          <h2 className="ord-section-title">{translate("acct.ord.shipments")}</h2>
          {order.shopOrders.map((shipment) => (
            <OrderShipmentCard
              key={shipment.id}
              shipment={shipment}
              snapshot={snapshotOf(shipment)}
              currency={order.currencyCode}
              onNavigate={onNavigate}
              onAction={setAction}
            />
          ))}

          <section className="no-print" aria-labelledby="ord-help">
            <h2 id="ord-help" className="ord-section-title">{translate("acct.ord.help")}</h2>
            <div className="acct-tiles">
              {helpTiles
                .filter(([, , deliveredOnly]) => !deliveredOnly || order.orderStatus === 5)
                .map(([key, icon]) => (
                  <button key={key} type="button" className="card acct-tile" onClick={() => setAction(key)}>
                    <span className="acct-tile__icon"><Icon name={icon} size={22} /></span>
                    <strong>{translate("acct.ord.modal." + key)}</strong>
                    <span className="muted">{translate("acct.ord.modal." + key + "Text")}</span>
                    <Icon name="chevronRight" size={18} />
                  </button>
                ))}
            </div>
          </section>

          {action === "support" && (
            <Modal size="lg" title={translate("acct.ord.modal.support")} onClose={close}>
              <OrderSupport orderId={order.id} shipments={order.document?.shipments || []} />
            </Modal>
          )}
          {action === "returns" && (
            <Modal size="md" title={translate("acct.ord.modal.returns")} onClose={close}>
              <CustomerReturns orderId={order.id} currency={order.currencyCode} />
            </Modal>
          )}
          {action === "refund" && (
            <Modal
              size="md"
              title={translate("acct.ord.modal.refund")}
              onClose={close}
              footer={canRefund && <Button icon="plus" onClick={() => setAction("refundRequest")}>{translate("acct.request.refundTitle")}</Button>}
            >
              <RefundHistory orderId={order.id} currency={order.currencyCode} revision={revision} />
            </Modal>
          )}
          {action === "refundRequest" && (
            <Modal size="sm" title={translate("acct.request.refundTitle")} onClose={() => setAction("refund")}>
              <OrderRequestForm
                orderId={order.id}
                kind="refund"
                maximum={refundable}
                onCancel={() => setAction("refund")}
                onSaved={() => {
                  setRevision((value) => value + 1);
                  refresh();
                  setAction("refund");
                }}
              />
            </Modal>
          )}
          {action === "dispute" && (
            <Modal size="sm" title={translate("acct.ord.modal.dispute")} onClose={close}>
              <OrderRequestForm orderId={order.id} kind="dispute" onCancel={close} onSaved={close} />
            </Modal>
          )}
          {action === "quality" && (
            <Modal size="sm" title={translate("acct.quality.title")} onClose={close}>
              <QualityIssueForm orderId={order.id} onCancel={close} onSaved={() => setAction("support")} />
            </Modal>
          )}
          {action === "review" && (
            <Modal size="md" title={translate("acct.ord.modal.review")} onClose={close}>
              <OrderReviews order={order} />
            </Modal>
          )}
          {action === "tracking" && (
            <Modal size="md" title={translate("acct.ord.modal.tracking")} onClose={close}>
              {order.shopOrders.length ? (
                order.shopOrders.map((shipment) => (
                  <OrderShipmentCard
                    key={shipment.id}
                    shipment={shipment}
                    snapshot={snapshotOf(shipment)}
                    currency={order.currencyCode}
                    onNavigate={onNavigate}
                  />
                ))
              ) : (
                <EmptyState icon="truck" />
              )}
            </Modal>
          )}
          {cancel && (
            <ConfirmDialog
              title={translate("acct.ord.cancelTitle")}
              message={translate("acct.ord.cancelMessage")}
              confirmLabel={translate("acct.ord.cancelConfirm")}
              onClose={() => setCancel(false)}
              onConfirm={() => act(() => allApi.orders.cancel(order.id), translate("acct.ord.cancelled"))}
            />
          )}
        </>
      )}
    </section>
  );
}
