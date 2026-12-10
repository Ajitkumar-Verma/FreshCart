import { ProductImage } from "../catalog/ProductImage";
import { SubstitutionPanel } from "./SubstitutionPanel";
import { ShipmentTrackingView } from "../../features/ShipmentTracking";
import { orderStates } from "../../constants/commerce";
import { routes } from "../../constants/routes";
import { dateOnly, money } from "../../utils/format";
export function OrderShipmentCard({
  shipment,
  snapshot,
  currency,
  onNavigate,
  onAction,
}) {
  return (
    <article className="order-shipment-card">
      <header>
        <div>
          <h2>{orderStates[shipment.status] || "Order received"}</h2>
          <p>
            {snapshot?.shopName || "Local shop"} · Delivery{" "}
            {dateOnly(shipment.deliveryDate)}
          </p>
        </div>
        {onAction && (
          <div className="order-shipment-actions no-print">
            <button
              className="button button--purchase"
              onClick={() => onAction("tracking")}
            >
              Track shipment
            </button>
            <button
              className="button button--secondary"
              onClick={() => onAction("support")}
            >
              Get product support
            </button>
            {shipment.status === 5 && (
              <button
                className="button button--secondary"
                onClick={() => onAction("returns")}
              >
                Return an item
              </button>
            )}
          </div>
        )}
      </header>
      {shipment.items.map((item) => {
        const freshness = [
          ["Origin", item.origin],
          ["Season", item.season],
          ["Grade / size", item.grade],
          ["Packed on", item.packedOn ? dateOnly(item.packedOn) : null],
          ["Storage", item.storageInstructions],
          ["Seller-provided certification", item.certificationName],
          ["Certification reference", item.certificationReference],
        ].filter(([, value]) => Boolean(value));

        const substitutionLabel =
          item.substitutionPreference === 1
            ? "Ask me before any alternative"
            : item.substitutionPreference === 2
              ? "Show alternatives up to " +
                money(item.maximumSubstituteUnitPrice, currency) +
                " per unit; customer approval required"
              : "Do not substitute";
        return (
          <div key={item.id} className="order-product">
            <button
              className="media-link"
              disabled={!item.productId}
              onClick={() =>
                onNavigate(routes.productPagePrefix + item.productId)
              }
              aria-label={"View " + item.productName}
            >
              <ProductImage src={item.imageUrl} name={item.productName} />
            </button>
            <div>
              {item.productId ? (
                <button
                  className="product-name-link"
                  onClick={() =>
                    onNavigate(routes.productPagePrefix + item.productId)
                  }
                >
                  {item.productName}
                </button>
              ) : (
                <strong>{item.productName}</strong>
              )}
              <p>
                {item.quantity} {item.unitName} ·{" "}
                {money(item.unitPrice, currency)} each
              </p>
              <p className="muted">
                Unavailable item preference: {substitutionLabel}
              </p>
              <strong>{money(item.lineTotal, currency)}</strong>
              {freshness.length > 0 && (
                <details className="order-product-freshness">
                  <summary>Product sourcing and handling</summary>
                  <dl>
                    {freshness.map(([label, value]) => (
                      <div key={label}>
                        <dt>{label}</dt>
                        <dd>{value}</dd>
                      </div>
                    ))}
                  </dl>
                  <p>
                    Product details were provided by the seller at the time of
                    purchase. Certification claims have not been independently
                    verified by FreshCart.
                  </p>
                </details>
              )}
            </div>
          </div>
        );
      })}
      <SubstitutionPanel shipmentId={shipment.id} currency={currency} />
      <ShipmentTrackingView tracking={shipment.tracking} />
    </article>
  );
}
