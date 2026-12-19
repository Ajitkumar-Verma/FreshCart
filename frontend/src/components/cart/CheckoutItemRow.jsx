import { Select } from "../ui/FormField";
import { ProductImage } from "../catalog/ProductImage";
import { money } from "../../utils/format";
import { routes } from "../../constants/routes";
export function CheckoutItemRow({
  item,
  disabled,
  direct,
  maximum,
  onQuantity,
  onNavigate,
  substitutionPreference = 0,
  maximumUnitPrice = "",
  onSubstitutionChange,
  onMaximumUnitPriceChange,
}) {
  const view = () =>
    item.productId && onNavigate(routes.productPagePrefix + item.productId);
  return (
    <div className="checkout-product-row">
      <button
        type="button"
        className="media-link"
        disabled={!item.productId}
        onClick={view}
        aria-label={"View " + item.productName}
      >
        <ProductImage src={item.imageUrl} name={item.productName} />
      </button>
      <div>
        <button
          className="product-name-link"
          disabled={!item.productId}
          onClick={view}
        >
          {item.productName}
        </button>
        <p className={item.isAvailable ? "stock-available" : "danger-text"}>
          {item.unitName} ·{" "}
          {direct
            ? "Branch availability checked before purchase"
            : item.isAvailable
              ? "Available"
              : "Unavailable"}
        </p>
        <div className="basket-quantity">
          <button
            type="button"
            disabled={disabled || (direct && item.quantity <= 1)}
            aria-label={"Reduce " + item.productName + " quantity"}
            onClick={() => onQuantity(Number(item.quantity) - 1)}
          >
            −
          </button>
          <output>{item.quantity}</output>
          <button
            type="button"
            disabled={disabled || item.quantity >= maximum}
            aria-label={"Add one " + item.productName}
            onClick={() => onQuantity(Number(item.quantity) + 1)}
          >
            +
          </button>
        </div>
        {!direct && (
          <button
            type="button"
            className="text-button"
            disabled={disabled}
            onClick={() => onQuantity(0)}
          >
            Remove
          </button>
        )}
        <fieldset className="substitution-choice" disabled={disabled}>
          <legend>If unavailable</legend>
          <Select
            className="input"
            aria-label={`Substitution preference for ${item.productName}`}
            value={substitutionPreference}
            onChange={(event) =>
              onSubstitutionChange?.(Number(event.target.value))
            }
          >
            <option value={0}>Do not substitute</option>
            <option value={1}>Ask me before any alternative</option>
            <option value={2}>Show alternatives up to a price limit</option>
          </Select>
          {substitutionPreference === 2 && (
            <label className="substitution-price">
              Maximum unit price{" "}
              <input
                className="input"
                type="number"
                min={item.unitPrice}
                step="0.01"
                value={maximumUnitPrice}
                onChange={(event) =>
                  onMaximumUnitPriceChange?.(event.target.value)
                }
              />
            </label>
          )}
          {substitutionPreference > 0 && (
            <small>
              We’ll wait for your approval before any alternative is fulfilled.
            </small>
          )}
        </fieldset>
      </div>
      <strong>{money(item.lineTotal, item.currencyCode)}</strong>
    </div>
  );
}
