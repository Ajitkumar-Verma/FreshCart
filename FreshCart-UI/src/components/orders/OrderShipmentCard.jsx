import { routes } from "../../config/routes";
import { translate } from "../../translations";
import { dateOnly, money } from "../../utils/format";
import { Button } from "../Button";
import { ProductImage } from "../catalog/ProductImage";
import { StatusChip } from "../StatusChip";
import { orderStatusLabel, orderTone } from "./orderStatus";
import { ShipmentTrackingView } from "./ShipmentTracking";
import { SubstitutionPanel } from "./SubstitutionPanel";

/** One shop's shipment: status, delivery date, its items and the substitution and tracking details. */
export function OrderShipmentCard({ shipment, snapshot, currency, onNavigate, onAction }) {
  return (
    <article className="card ord-shipment">
      <header className="ord-shipment__head">
        <div>
          <StatusChip tone={orderTone[shipment.status] || "neutral"}>{orderStatusLabel(shipment.status)}</StatusChip>
          <h2>{snapshot?.shopName || translate("nav.localShop")}</h2>
          <p className="muted">{translate("acct.ord.deliveryOn", { date: dateOnly(shipment.deliveryDate) })}</p>
        </div>
        {onAction && (
          <div className="workflow-actions no-print">
            <Button size="small" icon="truck" onClick={() => onAction("tracking")}>{translate("acct.ord.track")}</Button>
            <Button size="small" variant="secondary" onClick={() => onAction("support")}>{translate("acct.ord.getHelp")}</Button>
            {shipment.status === 5 && (
              <Button size="small" variant="secondary" onClick={() => onAction("returns")}>{translate("acct.ord.returnItem")}</Button>
            )}
          </div>
        )}
      </header>
      {shipment.items.map((item) => {
        const freshness = [
          ["acct.ord.origin", item.origin],
          ["acct.ord.season", item.season],
          ["acct.ord.grade", item.grade],
          ["acct.ord.packedOn", item.packedOn ? dateOnly(item.packedOn) : null],
          ["acct.ord.storage", item.storageInstructions],
          ["acct.ord.certification", item.certificationName],
          ["acct.ord.certificationRef", item.certificationReference],
        ].filter(([, value]) => Boolean(value));
        const substitution =
          item.substitutionPreference === 1
            ? translate("acct.ord.subAsk")
            : item.substitutionPreference === 2
              ? translate("acct.ord.subMax", { price: money(item.maximumSubstituteUnitPrice, currency) })
              : translate("acct.ord.subNone");
        return (
          <div key={item.id} className="ord-line ord-line--large">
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
              {item.productId ? (
                <button type="button" className="product-name-link" onClick={() => onNavigate(routes.productPagePrefix + item.productId)}>
                  {item.productName}
                </button>
              ) : (
                <strong>{item.productName}</strong>
              )}
              <p>{item.quantity} {item.unitName} · {translate("acct.ord.each", { price: money(item.unitPrice, currency) })}</p>
              <p className="muted">{translate("acct.ord.subPreference", { value: substitution })}</p>
              <strong>{money(item.lineTotal, currency)}</strong>
              {freshness.length > 0 && (
                <details className="order-product-freshness">
                  <summary>{translate("acct.ord.sourcing")}</summary>
                  <dl>
                    {freshness.map(([label, value]) => (
                      <div key={label}>
                        <dt>{translate(label)}</dt>
                        <dd>{value}</dd>
                      </div>
                    ))}
                  </dl>
                  <p>{translate("acct.ord.sourcingNote")}</p>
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
