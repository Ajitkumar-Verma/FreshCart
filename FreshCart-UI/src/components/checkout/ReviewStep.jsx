import { translate } from "../../translations/index.js";
import { dateOnly } from "../../utils/format";
import { Icon } from "../Icon";

/** Step 4: read-only recap with Change links, followed by the items (children). */
export function ReviewStep({ address, branches, date, onEditStep, paymentMethod, selection, shopIds, shops, children }) {
  return (
    <div className="step-panel">
      <div className="step-panel__heading">
        <div>
          <h2>{translate("store.checkout.reviewTitle")}</h2>
          <p className="muted">{translate("store.checkout.reviewHint")}</p>
        </div>
      </div>
      <dl className="review-recap">
        <div>
          <dt><Icon name="pin" size={16} /> {translate("store.checkout.addressTitle")}</dt>
          <dd>
            {address ? <>{address.label} · {address.addressLine}, {address.city} {address.postalCode}</> : "—"}
            <button type="button" className="text-button" onClick={() => onEditStep(0)}>{translate("store.checkout.change")}</button>
          </dd>
        </div>
        <div>
          <dt><Icon name="truck" size={16} /> {translate("store.checkout.deliveryTitle")}</dt>
          <dd>
            {dateOnly(date)}
            {shopIds.map((shopId) => {
              const branch = (branches[shopId] || []).find((item) => item.id === selection[shopId]?.branchId);
              return (
                <span className="review-recap__line" key={shopId}>
                  {shops.find((shop) => shop.id === shopId)?.name || ""} · {branch?.name || "—"}
                </span>
              );
            })}
            <button type="button" className="text-button" onClick={() => onEditStep(1)}>{translate("store.checkout.change")}</button>
          </dd>
        </div>
        <div>
          <dt><Icon name="shield" size={16} /> {translate("store.checkout.paymentTitle")}</dt>
          <dd>
            {translate(paymentMethod === "1" ? "store.payment.online" : "store.payment.cod")}
            <button type="button" className="text-button" onClick={() => onEditStep(2)}>{translate("store.checkout.change")}</button>
          </dd>
        </div>
      </dl>
      {children}
    </div>
  );
}
