import { Icon } from "../Icon";
import { QuantityStepper } from "../QuantityStepper";
import { StatusChip } from "../StatusChip";
import { ProductImage } from "../catalog/ProductImage";
import { money } from "../../utils/format";
import { purchaseQuantityLimits } from "../../config/commerce";
import { routes } from "../../config/routes";
import { translate } from "../../translations/index.js";

export function CartItemRow({
  item,
  selected,
  disabled,
  onSelect,
  onQuantity,
  onNavigate,
  onSave,
}) {
  const view = () =>
    item.productId && onNavigate(routes.productPagePrefix + item.productId);
  return (
    <article className={"cart-item" + (selected ? "" : " cart-item--unselected")}>
      <label className="cart-item__check">
        <input
          type="checkbox"
          aria-label={translate("store.cart.select", { name: item.productName })}
          checked={selected}
          disabled={disabled}
          onChange={onSelect}
        />
      </label>
      <button
        type="button"
        className="media-link cart-item__image"
        disabled={!item.productId}
        onClick={view}
        aria-label={translate("catalog.viewProduct", { name: item.productName })}
      >
        <ProductImage src={item.imageUrl} name={item.productName} />
      </button>
      <div className="cart-item__info">
        <button type="button" className="product-name-link" disabled={!item.productId} onClick={view}>
          {item.productName}
        </button>
        <p className="muted cart-item__pack">
          {item.unitQuantity} {item.unitName} · {translate("store.cart.sku", { sku: item.sku })}
        </p>
        <StatusChip tone={item.isAvailable ? "success" : "danger"}>
          {translate(item.isAvailable ? "catalog.available" : "store.cart.unavailable")}
        </StatusChip>
      </div>
      <div className="cart-item__price">
        <strong>{money(item.lineTotal, item.currencyCode)}</strong>
        <small className="muted">{translate("store.cart.each", { price: money(item.unitPrice, item.currencyCode) })}</small>
      </div>
      <div className="cart-item__actions">
        <QuantityStepper
          name={item.productName}
          value={item.quantity}
          min={1}
          max={purchaseQuantityLimits.maximum}
          removeAtMin
          disabled={disabled}
          onChange={onQuantity}
        />
        <button type="button" className="text-button" disabled={disabled || !item.productId} onClick={onSave}>
          <Icon name="heart" size={16} /> {translate("store.cart.saveForLater")}
        </button>
        <button type="button" className="text-button danger-text" disabled={disabled} onClick={() => onQuantity(0)}>
          <Icon name="trash" size={16} /> {translate("store.cart.delete")}
        </button>
      </div>
    </article>
  );
}
