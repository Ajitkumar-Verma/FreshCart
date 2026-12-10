import { useCallback, useEffect, useRef, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { FormField, TextInput } from "../components/ui/FormField";
import { OrderStatusForm } from "../components/orders/OrderStatusForm";
import { RevisionBalanceForm } from "../components/orders/RevisionBalanceForm";
import { OrderDocumentView } from "../features/OrderDocumentView";
import { OrderSupport } from "../features/Support";
import { orderStates, paymentStates } from "../constants/commerce";
import { routes } from "../constants/routes";
import { money } from "../utils/format";
import { toast } from "../features/toast";

export function ManagedOrderPage({ orderId, roles, onNavigate }) {
  if (!roles.includes("PlatformAdmin"))
    return (
      <section className="section narrow">
        <h1>Order management</h1>
        <p>
          This page requires platform administrator access. Shop staff can
          update their shipments from Shop orders.
        </p>
        <Button
          variant="secondary"
          onClick={() => onNavigate(routes.management)}
        >
          Open shop desk
        </Button>
      </section>
    );
  return <ManagedOrderDetails orderId={orderId} onNavigate={onNavigate} />;
}

function ManagedOrderDetails({ orderId, onNavigate }) {
  const [order, setOrder] = useState(null),
    [shops, setShops] = useState([]);
  const [loading, setLoading] = useState(true),
    [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  const [receipt, setReceipt] = useState("");
  const revision = useRef(0);
  useEffect(() => {
    window.scrollTo(0, 0);
  }, [orderId]);
  const load = useCallback(async () => {
    const current = ++revision.current;
    setLoading(true);
    setError("");
    try {
      const [detail, manageable] = await Promise.all([
        allApi.orders.get(orderId),
        allApi.shops.mine(),
      ]);
      if (current === revision.current) {
        setOrder(detail.data);
        setShops(manageable.data || []);
      }
    } catch (exception) {
      if (current === revision.current) setError(exception.message);
    } finally {
      if (current === revision.current) setLoading(false);
    }
  }, [orderId]);
  useEffect(() => {
    load();
    return () => {
      revision.current++;
    };
  }, [load]);
  useEffect(() => {
    window.addEventListener("freshcart:order-revised", load);
    return () => window.removeEventListener("freshcart:order-revised", load);
  }, [load]);
  const payment = order?.document?.payment;
  const shipmentsComplete =
    Boolean(order?.shopOrders.length) &&
    order.shopOrders.some((shipment) => shipment.status === 5) &&
    order.shopOrders.every((shipment) => [5, 6].includes(shipment.status));
  return (
    <section className="section managed-order-page">
      <nav className="breadcrumb" aria-label="Order management breadcrumb">
        <button
          className="text-button"
          onClick={() => onNavigate(routes.adminOrders)}
        >
          Customer orders
        </button>
        <span>›</span>
        <span>Manage order</span>
      </nav>
      <div className="section-heading">
        <h1>{order ? "Order " + order.orderNumber : "Manage order"}</h1>
        <Button variant="secondary" disabled={loading || busy} onClick={load}>
          Refresh order
        </Button>
      </div>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {loading ? (
        <p role="status">Loading order…</p>
      ) : (
        order && (
          <>
            <div className="card managed-order-summary">
              <div>
                <strong>
                  {order.document?.customerName || "Customer order"}
                </strong>
                <p>{order.document?.customerEmail}</p>
              </div>
              <div>
                <strong>{money(order.grandTotal, order.currencyCode)}</strong>
                <p>
                  {orderStates[order.orderStatus]} ·{" "}
                  {paymentStates[order.paymentStatus]}
                </p>
              </div>
            </div>
            <h2>Update shipment status</h2>
            <p className="muted">
              Update each shop shipment separately. The overall order status
              follows the shipments, and each saved change notifies the
              customer. Payment status is recorded separately.
            </p>
            <div className="managed-order-shipments">
              {order.shopOrders.map((shipment) => {
                const snapshot = order.document?.shipments.find(
                  (entry) => entry.shopOrderId === shipment.id,
                );
                const shopName =
                  snapshot?.shopName ||
                  shops.find((shop) => shop.id === shipment.shopId)?.name ||
                  "Shop shipment";
                return (
                  <section
                    className="card managed-shipment"
                    aria-label={shopName + " status"}
                    key={shipment.id}
                  >
                    <div className="panel-heading">
                      <h3>
                        {shopName}
                        {snapshot?.branchName && " · " + snapshot.branchName}
                      </h3>
                      <strong className="status-pill">
                        {orderStates[shipment.status]}
                      </strong>
                    </div>
                    <p>
                      {shipment.items
                        .map((item) => item.productName)
                        .join(", ")}
                    </p>
                    <OrderStatusForm
                      key={shipment.id + ":" + shipment.status}
                      shipment={shipment}
                      disabled={busy}
                      onBusy={setBusy}
                      onSaved={load}
                    />
                  </section>
                );
              })}
            </div>
            {shipmentsComplete &&
              order.orderStatus === 5 &&
              payment?.method === 0 &&
              payment.status === 0 && (
                <form
                  className="form-card"
                  onSubmit={async (event) => {
                    event.preventDefault();
                    if (busy) return;
                    setBusy(true);
                    setError("");
                    try {
                      await allApi.orders.confirmCash(order.id, {
                        receiptReference: receipt.trim(),
                      });
                      setReceipt("");
                      await load();
                      toast.success(
                        "Cash receipt recorded. The customer has been notified.",
                      );
                    } catch (exception) {
                      setError(exception.message);
                    } finally {
                      setBusy(false);
                    }
                  }}
                >
                  <h2>Record cash received</h2>
                  <FormField label="Receipt reference">
                    <TextInput
                      required
                      disabled={busy}
                      maxLength={200}
                      value={receipt}
                      onChange={(event) => setReceipt(event.target.value)}
                    />
                  </FormField>
                  <Button disabled={busy || !receipt.trim()}>
                    Confirm cash received
                  </Button>
                </form>
              )}
            <RevisionBalanceForm order={order} onSaved={load} />
            {order.document && <OrderDocumentView document={order.document} />}
            <OrderSupport orderId={order.id} allowCreate={false} />
          </>
        )
      )}
    </section>
  );
}
