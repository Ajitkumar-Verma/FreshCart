import { ShipmentTrackingEditor } from "../features/ShipmentTracking";
import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { Select } from "../components/ui/FormField";
import { orderStates } from "../constants/commerce";
import { OrderStatusForm } from "../components/orders/OrderStatusForm";
import { SubstitutionPanel } from "../components/orders/SubstitutionPanel";
import { dateOnly, money } from "../utils/format";

export function ShopOrdersPanel({ shops, isAdmin, onOpenCustomer }) {
  const [shopId, setShopId] = useState("");
  const [orders, setOrders] = useState([]);
  const [branches, setBranches] = useState([]);
  const [details, setDetails] = useState({});
  const [busy, setBusy] = useState("");
  const [error, setError] = useState("");
  const load = async () =>
    setOrders((await allApi.shopOrders.list(shopId)).data || []);
  useEffect(() => {
    setShopId((current) =>
      shops.some((shop) => shop.id === current) ? current : shops[0]?.id || "",
    );
  }, [shops]);
  useEffect(() => {
    let active = true;
    setOrders([]);
    setDetails({});
    setBranches([]);
    setError("");
    if (shopId)
      Promise.all([
        allApi.shopOrders.list(shopId),
        allApi.branches.list(shopId),
      ])
        .then(([list, locations]) => {
          if (active) {
            setOrders(list.data || []);
            setBranches(locations.data || []);
          }
        })
        .catch((exception) => {
          if (active) setError(exception.message);
        });
    return () => {
      active = false;
    };
  }, [shopId]);
  const open = async (order) => {
    if (details[order.id]) {
      setDetails((current) => ({ ...current, [order.id]: null }));
      return;
    }
    setBusy(order.id);
    setError("");
    try {
      const result = await allApi.orders.get(order.orderId);
      const line = result.data.shopOrders?.find((item) => item.id === order.id);
      if (!line) throw new Error("This shop shipment is no longer accessible.");
      setDetails((current) => ({
        ...current,
        [order.id]: { ...line, currencyCode: result.data.currencyCode },
      }));
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy("");
    }
  };
  return (
    <div className="management-panel">
      <div className="panel-heading">
        <h2>Shop orders</h2>
        <Select
          disabled={Boolean(busy)}
          value={shopId}
          onChange={(event) => setShopId(event.target.value)}
          options={shops.map((shop) => ({ value: shop.id, label: shop.name }))}
        />
      </div>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {orders.map((order) => (
        <article className="shop-order-detail" key={order.id}>
          <div className="panel-heading">
            <div>
              <strong>{order.orderNumber}</strong>
              <small> · {orderStates[order.status]}</small>
              <p>
                Delivery {dateOnly(order.deliveryDate)} ·{" "}
                {branches.find((branch) => branch.id === order.shopBranchId)
                  ?.name || "Dispatch branch"}
              </p>
            </div>
            <div className="workflow-actions">
              {isAdmin && (
                <button
                  className="text-button"
                  onClick={() => onOpenCustomer(order.orderId)}
                >
                  Customer order & payment
                </button>
              )}
              <Button
                variant="secondary"
                disabled={Boolean(busy)}
                onClick={() => open(order)}
              >
                {details[order.id] ? "Hide items" : "View items"}
              </Button>
            </div>
          </div>
          {details[order.id] && (
            <>
              <ShipmentTrackingEditor
                shopId={shopId}
                shipment={order}
                initial={details[order.id].tracking}
              />
              {order.deliveryInstructions && (
                <p>
                  <strong>Customer delivery instructions:</strong>{" "}
                  {order.deliveryInstructions}
                </p>
              )}
              <div className="table-scroll">
                <table className="invoice-table">
                  <thead>
                    <tr>
                      <th>Item</th>
                      <th>Quantity</th>
                      <th>Unit price</th>
                      <th>Line total</th>
                      <th>Unavailable item preference</th>
                    </tr>
                  </thead>
                  <tbody>
                    {details[order.id].items.map((item) => (
                      <tr key={item.id}>
                        <td>
                          {item.productName}
                          <small>{item.unitName}</small>
                        </td>
                        <td>{item.quantity}</td>
                        <td>
                          {money(
                            item.unitPrice,
                            details[order.id].currencyCode,
                          )}
                        </td>
                        <td>
                          {money(
                            item.lineTotal,
                            details[order.id].currencyCode,
                          )}
                        </td>
                        <td>
                          {item.substitutionPreference === 1
                            ? "Ask customer and wait for approval"
                            : item.substitutionPreference === 2
                              ? `May suggest up to ${money(item.maximumSubstituteUnitPrice, details[order.id].currencyCode)} per unit; wait for approval`
                              : "No substitution"}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
              <p>
                Delivery{" "}
                {money(order.deliveryFee, details[order.id].currencyCode)} ·{" "}
                <strong>
                  Shipment total before coupon{" "}
                  {money(order.shopOrderTotal, details[order.id].currencyCode)}
                </strong>
              </p>
            </>
          )}
          {details[order.id] && (
            <SubstitutionPanel
              shipmentId={order.id}
              shopId={shopId}
              items={details[order.id].items}
              currency={details[order.id].currencyCode}
            />
          )}
          <OrderStatusForm
            key={order.id + ":" + order.status}
            shipment={order}
            disabled={Boolean(busy)}
            onSaved={async () => {
              setDetails((current) => ({ ...current, [order.id]: null }));
              await load();
            }}
          />
        </article>
      ))}
      {shopId && !orders.length && !error && (
        <p className="muted">No orders for this shop.</p>
      )}
    </div>
  );
}
