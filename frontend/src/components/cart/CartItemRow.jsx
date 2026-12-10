import { Icon } from "../ui/Icon";
import { ProductImage } from "../catalog/ProductImage";
import { money } from "../../utils/format";
import { purchaseQuantityLimits } from "../../constants/commerce";
import { routes } from "../../constants/routes";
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
    <article
      className={"basket-item " + (!selected ? "basket-item--unselected" : "")}
    >
      <input
        type="checkbox"
        className="basket-item__check"
        aria-label={"Select " + item.productName}
        checked={selected}
        disabled={disabled}
        onChange={onSelect}
      />
      <button
        className="media-link"
        disabled={!item.productId}
        onClick={view}
        aria-label={"View " + item.productName}
      >
        <ProductImage src={item.imageUrl} name={item.productName} />
      </button>
      <div className="basket-item__info">
        <button
          className="product-name-link"
          disabled={!item.productId}
          onClick={view}
        >
          {item.productName}
        </button>
        <p className={item.isAvailable ? "stock-available" : "danger-text"}>
          {item.isAvailable ? "Available" : "Currently unavailable"}
        </p>
        <p className="muted">
          {item.unitQuantity} {item.unitName} · SKU {item.sku}
        </p>
        <small>
          Delivery options and included GST are confirmed at checkout.
        </small>
        <div className="basket-item__actions">
          <div className="basket-quantity">
            <button
              disabled={disabled}
              aria-label={
                item.quantity <= 1
                  ? "Remove " + item.productName
                  : "Reduce " + item.productName + " quantity"
              }
              onClick={() => onQuantity(Number(item.quantity) - 1)}
            >
              {item.quantity <= 1 ? <Icon name="trash" size={17} /> : "−"}
            </button>
            <output aria-label="Quantity">{item.quantity}</output>
            <button
              disabled={
                disabled || item.quantity >= purchaseQuantityLimits.maximum
              }
              aria-label={"Increase " + item.productName + " quantity"}
              onClick={() => onQuantity(Number(item.quantity) + 1)}
            >
              <Icon name="plus" size={18} />
            </button>
          </div>
          <button
            className="text-button"
            disabled={disabled}
            onClick={() => onQuantity(0)}
          >
            Delete
          </button>
          <button
            className="text-button"
            disabled={disabled || !item.productId}
            onClick={onSave}
          >
            Save for later
          </button>
        </div>
      </div>
      <div className="basket-item__price">
        <strong>{money(item.lineTotal, item.currencyCode)}</strong>
        <small>{money(item.unitPrice, item.currencyCode)} each</small>
      </div>
    </article>
  );
}
