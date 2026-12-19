import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { EmptyState } from "../../components/EmptyState";
import { FormField, TextInput } from "../../components/FormField";
import { Icon } from "../../components/Icon";
import { Modal } from "../../components/Modal";
import { ModalFormActions } from "../../components/ModalFormActions";
import { OrderDocumentView } from "../../components/orders/OrderDocumentView";
import { OrderStepper } from "../../components/orders/OrderStepper";
import { OrderSupport } from "../../components/orders/Support";
import { orderStatusLabel, orderTone, paymentStatusLabel } from "../../components/orders/orderStatus";
import { Skeleton } from "../../components/Skeleton";
import { StatusChip } from "../../components/StatusChip";
import { ValidatedForm } from "../../components/ValidatedForm";
import { routes } from "../../config/routes";
import { OrderStatusForm } from "../../forms/OrderStatusForm";
import { RevisionBalanceForm } from "../../forms/RevisionBalanceForm";
import { useFormSubmit } from "../../hooks/useFormSubmit";
import { useResource } from "../../hooks/useResource";
import { translate } from "../../translations";
import { money } from "../../utils/format";
import { toast } from "../../utils/toast";

export function ManagedOrderPage({ orderId, roles, onNavigate }) {
  if (!roles.includes("PlatformAdmin"))
    return (
      <section className="section narrow">
        <EmptyState icon="lock" title={translate("acct.managed.title")} hint={translate("acct.managed.denied")}>
          <Button variant="secondary" onClick={() => onNavigate(routes.management)}>{translate("acct.managed.openDesk")}</Button>
        </EmptyState>
      </section>
    );
  return <ManagedOrderDetails orderId={orderId} onNavigate={onNavigate} />;
}

function CashReceiptForm({ orderId, onSaved, onCancel }) {
  const [receipt, setReceipt] = useState("");
  const action = useFormSubmit();
  return (
    <ValidatedForm
      errors={action.fieldErrors}
      onSubmit={(event) => {
        event.preventDefault();
        action.submit(async () => {
          await allApi.orders.confirmCash(orderId, { receiptReference: receipt.trim() });
          toast.success(translate("acct.managed.cashSaved"));
          await onSaved();
        });
      }}
    >
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("acct.managed.receipt")}>
          <TextInput name="receiptReference" required maxLength={200} value={receipt} onChange={(event) => setReceipt(event.target.value)} />
        </FormField>
      </fieldset>
      <ModalFormActions busy={action.busy} busyLabel={translate("acct.saving")} label={translate("acct.managed.cashConfirm")} error={action.error} disabled={!receipt.trim()} onCancel={onCancel} />
    </ValidatedForm>
  );
}

function ManagedOrderDetails({ orderId, onNavigate }) {
  const resource = useResource(`/api/orders/${orderId}`);
  const shopsResource = useResource("/api/shops/mine", { errorPage: false });
  const order = resource.data;
  const shops = shopsResource.data || [];
  const [busy, setBusy] = useState(false),
    [modal, setModal] = useState(null);
  const { refresh } = resource;
  useEffect(() => {
    window.scrollTo(0, 0);
  }, [orderId]);
  useEffect(() => {
    window.addEventListener("freshcart:order-revised", refresh);
    return () => window.removeEventListener("freshcart:order-revised", refresh);
  }, [refresh]);
  const payment = order?.document?.payment;
  const shipmentsComplete =
    Boolean(order?.shopOrders.length) &&
    order.shopOrders.some((shipment) => shipment.status === 5) &&
    order.shopOrders.every((shipment) => [5, 6].includes(shipment.status));
  const awaitingCash = shipmentsComplete && order.orderStatus === 5 && payment?.method === 0 && payment.status === 0;

  return (
    <section className="section ord-page managed-order-page">
      <nav className="breadcrumb" aria-label={translate("acct.managed.breadcrumb")}>
        <button type="button" className="text-button" onClick={() => onNavigate(routes.adminOrders)}>
          <Icon name="arrowLeft" size={16} /> {translate("acct.managed.customerOrders")}
        </button>
      </nav>
      <header className="acct-head">
        <div className="acct-head__text">
          <p className="eyebrow">{translate("acct.managed.eyebrow")}</p>
          <h1>{order ? translate("acct.ord.number", { number: order.orderNumber }) : translate("acct.managed.title")}</h1>
        </div>
        <div className="acct-head__actions">
          <Button variant="secondary" icon="refresh" disabled={busy} loading={resource.loading && Boolean(order)} onClick={refresh}>
            {translate("acct.managed.refresh")}
          </Button>
        </div>
      </header>
      {resource.error && !order && <Alert type="error">{resource.error.message}</Alert>}
      {resource.loading && !order && <Skeleton height={200} radius="18px" />}
      {order && (
        <>
          <section className="card managed-order-summary">
            <div>
              <strong>{order.document?.customerName || translate("acct.managed.customerOrder")}</strong>
              <p className="muted">{order.document?.customerEmail}</p>
            </div>
            <div>
              <strong>{money(order.grandTotal, order.currencyCode)}</strong>
              <p className="row">
                <StatusChip tone={orderTone[order.orderStatus] || "neutral"}>{orderStatusLabel(order.orderStatus)}</StatusChip>
                <StatusChip dot={false}>{paymentStatusLabel(order.paymentStatus)}</StatusChip>
              </p>
            </div>
          </section>

          <h2 className="ord-section-title">{translate("acct.managed.shipments")}</h2>
          <p className="muted">{translate("acct.managed.shipmentsText")}</p>
          <div className="managed-order-shipments">
            {order.shopOrders.map((shipment) => {
              const snapshot = order.document?.shipments.find((entry) => entry.shopOrderId === shipment.id);
              const shopName = snapshot?.shopName || shops.find((shop) => shop.id === shipment.shopId)?.name || translate("acct.managed.shopShipment");
              return (
                <section className="card managed-shipment" aria-label={shopName} key={shipment.id}>
                  <header className="row ord-modal-head">
                    <h3>{shopName}{snapshot?.branchName && " · " + snapshot.branchName}</h3>
                    <StatusChip tone={orderTone[shipment.status] || "neutral"}>{orderStatusLabel(shipment.status)}</StatusChip>
                  </header>
                  <OrderStepper status={shipment.status} />
                  <p className="muted">{shipment.items.map((item) => item.productName).join(", ")}</p>
                  <Button variant="secondary" icon="edit" disabled={busy} onClick={() => setModal({ type: "status", shipment, shopName })}>
                    {translate("acct.status.update")}
                  </Button>
                </section>
              );
            })}
          </div>

          {awaitingCash && (
            <div className="card ord-callout">
              <div>
                <h2>{translate("acct.managed.cashTitle")}</h2>
                <p className="muted">{translate("acct.managed.cashText")}</p>
              </div>
              <Button onClick={() => setModal({ type: "cash" })}>{translate("acct.managed.cashOpen")}</Button>
            </div>
          )}
          <RevisionBalanceForm order={order} onSaved={refresh} />
          {order.document && <OrderDocumentView document={order.document} />}
          <OrderSupport orderId={order.id} allowCreate={false} />

          {modal?.type === "status" && (
            <Modal title={translate("acct.managed.statusTitle", { name: modal.shopName })} size="sm" busy={busy} onClose={() => !busy && setModal(null)}>
              <OrderStatusForm
                key={modal.shipment.id + ":" + modal.shipment.status}
                shipment={modal.shipment}
                disabled={busy}
                onBusy={setBusy}
                onCancel={() => setModal(null)}
                onSaved={async () => {
                  refresh();
                  setModal(null);
                }}
              />
            </Modal>
          )}
          {modal?.type === "cash" && (
            <Modal title={translate("acct.managed.cashTitle")} size="sm" onClose={() => setModal(null)}>
              <CashReceiptForm
                orderId={order.id}
                onCancel={() => setModal(null)}
                onSaved={async () => {
                  refresh();
                  setModal(null);
                }}
              />
            </Modal>
          )}
        </>
      )}
    </section>
  );
}
