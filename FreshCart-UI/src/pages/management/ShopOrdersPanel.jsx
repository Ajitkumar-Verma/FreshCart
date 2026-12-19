import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { Button } from "../../components/Button";
import { EmptyState } from "../../components/EmptyState";
import { StatusChip } from "../../components/StatusChip";
import { EntityManager } from "../../components/operations/EntityManager";
import { ScopeSelect } from "../../components/operations/ScopeSelect";
import { StatusFilter } from "../../components/operations/StatusFilter";
import { orderStatusLabel, orderTone } from "../../components/orders/orderStatus";
import { ShipmentTrackingEditor } from "../../components/orders/ShipmentTracking";
import { SubstitutionPanel } from "../../components/orders/SubstitutionPanel";
import { Spinner } from "../../components/Spinner";
import { orderStates } from "../../config/commerce";
import { OrderStatusForm } from "../../forms/OrderStatusForm";
import { translate } from "../../translations";
import { dateOnly, money } from "../../utils/format";

function substitutionText(item, currency) {
  if (item.substitutionPreference === 1) return translate("mgmt.shopOrders.subAsk");
  if (item.substitutionPreference === 2)
    return translate("mgmt.shopOrders.subLimit", { price: money(item.maximumSubstituteUnitPrice, currency) });
  return translate("mgmt.shopOrders.subNone");
}

/** Everything about one shop shipment: items, tracking, substitutions and the next status. */
function ShipmentDetails({ shopId, order, branchName, isAdmin, onOpenCustomer, onChanged, onClose }) {
  const [line, setLine] = useState(null);
  const [error, setError] = useState("");
  const load = async () => {
    try {
      const result = await allApi.orders.get(order.orderId);
      const found = result.data.shopOrders?.find((item) => item.id === order.id);
      if (!found) throw new Error(translate("mgmt.shopOrders.gone"));
      setLine({ ...found, currencyCode: result.data.currencyCode });
    } catch (exception) {
      setError(exception.message);
    }
  };
  useEffect(() => {
    load();
  }, [order.id]);
  if (error) return <p className="field__error" role="alert">{error}</p>;
  if (!line) return <Spinner />;
  return (
    <div className="shop-order-detail">
      <dl className="entity-details">
        <div>
          <dt>{translate("mgmt.shopOrders.status")}</dt>
          <dd><StatusChip tone={orderTone[order.status] || "neutral"}>{orderStatusLabel(order.status)}</StatusChip></dd>
        </div>
        <div>
          <dt>{translate("mgmt.shopOrders.delivery")}</dt>
          <dd>{dateOnly(order.deliveryDate)} · {branchName}</dd>
        </div>
        {order.deliveryInstructions && (
          <div>
            <dt>{translate("mgmt.shopOrders.instructions")}</dt>
            <dd>{order.deliveryInstructions}</dd>
          </div>
        )}
        <div>
          <dt>{translate("mgmt.shopOrders.total")}</dt>
          <dd>
            {money(order.shopOrderTotal, line.currencyCode)} ({translate("mgmt.shopOrders.deliveryFee", { fee: money(order.deliveryFee, line.currencyCode) })})
          </dd>
        </div>
      </dl>
      {isAdmin && (
        <Button variant="secondary" onClick={() => onOpenCustomer(order.orderId)}>
          {translate("mgmt.shopOrders.customerOrder")}
        </Button>
      )}
      <h3>{translate("mgmt.shopOrders.items")}</h3>
      <div className="table-scroll">
        <table className="invoice-table">
          <thead>
            <tr>
              <th>{translate("mgmt.shopOrders.item")}</th>
              <th>{translate("mgmt.shopOrders.quantity")}</th>
              <th>{translate("mgmt.shopOrders.unitPrice")}</th>
              <th>{translate("mgmt.shopOrders.lineTotal")}</th>
              <th>{translate("mgmt.shopOrders.unavailable")}</th>
            </tr>
          </thead>
          <tbody>
            {line.items.map((item) => (
              <tr key={item.id}>
                <td>
                  {item.productName}
                  <small>{item.unitName}</small>
                </td>
                <td>{item.quantity}</td>
                <td>{money(item.unitPrice, line.currencyCode)}</td>
                <td>{money(item.lineTotal, line.currencyCode)}</td>
                <td>{substitutionText(item, line.currencyCode)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <h3>{translate("mgmt.shopOrders.tracking")}</h3>
      <ShipmentTrackingEditor shopId={shopId} shipment={order} initial={line.tracking} />
      <SubstitutionPanel shipmentId={order.id} shopId={shopId} items={line.items} currency={line.currencyCode} />
      <h3>{translate("mgmt.shopOrders.updateStatus")}</h3>
      <OrderStatusForm
        key={order.id + ":" + order.status}
        shipment={order}
        onCancel={onClose}
        onSaved={async () => {
          await onChanged?.();
          onClose();
        }}
      />
    </div>
  );
}

export function ShopOrdersPanel({ shops, isAdmin, onOpenCustomer }) {
  const [shopId, setShopId] = useState("");
  const [orders, setOrders] = useState([]);
  const [branches, setBranches] = useState([]);
  const [loading, setLoading] = useState(false);
  const [status, setStatus] = useState("");
  useEffect(() => {
    setShopId((current) => (shops.some((shop) => shop.id === current) ? current : shops[0]?.id || ""));
  }, [shops]);
  const load = async () => {
    if (!shopId) return;
    setLoading(true);
    try {
      const [list, locations] = await Promise.all([allApi.shopOrders.list(shopId), allApi.branches.list(shopId)]);
      setOrders(list.data || []);
      setBranches(locations.data || []);
    } catch {
      setOrders([]);
    } finally {
      setLoading(false);
    }
  };
  useEffect(() => {
    setOrders([]);
    setBranches([]);
    load();
  }, [shopId]);
  if (!shops.length) return <EmptyState hint={translate("mgmt.scope.noShops")} icon="store" />;
  const branchName = (order) => branches.find((branch) => branch.id === order.shopBranchId)?.name || translate("mgmt.inventory.dispatchBranch");
  const shown = status === "" ? orders : orders.filter((order) => String(order.status) === status);
  return (
    <EntityManager
      title={translate("mgmt.shopOrders.title")}
      entity={translate("mgmt.shopOrders.entity")}
      items={shown}
      loading={loading}
      emptyHint={translate("mgmt.shopOrders.none")}
      label={(order) => order.orderNumber}
      toolbar={<ScopeSelect shops={shops} value={shopId} onChange={setShopId} />}
      filters={
        <StatusFilter
          value={status}
          onChange={setStatus}
          options={orderStates.map((_, index) => ({ value: String(index), label: orderStatusLabel(index) }))}
        />
      }
      columns={[
        { key: "orderNumber", label: translate("mgmt.shopOrders.order"), value: (o) => o.orderNumber },
        {
          key: "status",
          label: translate("mgmt.shopOrders.status"),
          value: (o) => orderStatusLabel(o.status),
          render: (o) => <StatusChip tone={orderTone[o.status] || "neutral"}>{orderStatusLabel(o.status)}</StatusChip>,
        },
        { key: "delivery", label: translate("mgmt.shopOrders.delivery"), value: (o) => dateOnly(o.deliveryDate) },
        { key: "branch", label: translate("mgmt.scope.branch"), value: branchName },
        { key: "total", label: translate("mgmt.shopOrders.total"), value: (o) => money(o.shopOrderTotal) },
      ]}
      viewSize="lg"
      renderView={(order, close, changed) => (
        <ShipmentDetails
          shopId={shopId}
          order={order}
          branchName={branchName(order)}
          isAdmin={isAdmin}
          onOpenCustomer={onOpenCustomer}
          onChanged={changed}
          onClose={close}
        />
      )}
      rowActions={(order) => [
        ...(isAdmin ? [{ label: translate("mgmt.shopOrders.customerOrder"), onClick: () => onOpenCustomer(order.orderId) }] : []),
      ]}
      onChanged={load}
    />
  );
}
