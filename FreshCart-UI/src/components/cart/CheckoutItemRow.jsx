import { Select } from "../FormField";
import { QuantityStepper } from "../QuantityStepper";
import { StatusChip } from "../StatusChip";
import { ProductImage } from "../catalog/ProductImage";
import { money } from "../../utils/format";
import { routes } from "../../config/routes";
import { translate } from "../../translations/index.js";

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
    <div className="checkout-item">
      <button
        type="button"
        className="media-link checkout-item__image"
        disabled={!item.productId}
        onClick={view}
        aria-label={translate("catalog.viewProduct", { name: item.productName })}
      >
        <ProductImage src={item.imageUrl} name={item.productName} />
      </button>
      <div className="checkout-item__info">
        <button type="button" className="product-name-link" disabled={!item.productId} onClick={view}>
          {item.productName}
        </button>
        <p className="muted">{item.unitName}</p>
        <StatusChip tone={item.isAvailable || direct ? "success" : "danger"}>
          {direct
            ? translate("store.checkout.branchChecked")
            : translate(item.isAvailable ? "catalog.available" : "catalog.unavailable")}
        </StatusChip>
      </div>
      <strong className="checkout-item__total">{money(item.lineTotal, item.currencyCode)}</strong>
      <div className="checkout-item__qty">
        <QuantityStepper
          name={item.productName}
          value={item.quantity}
          min={1}
          max={maximum}
          removeAtMin={!direct}
          disabled={disabled}
          onChange={onQuantity}
        />
      </div>
      <fieldset className="substitution-choice checkout-item__substitution" disabled={disabled}>
        <legend>{translate("store.checkout.ifUnavailable")}</legend>
        <Select
          name={"substitution-" + item.productVariantId}
          aria-label={translate("store.checkout.substitutionFor", { name: item.productName })}
          value={substitutionPreference}
          onChange={(event) => onSubstitutionChange?.(Number(event.target.value))}
          options={[
            { value: 0, label: translate("store.checkout.substituteNone") },
            { value: 1, label: translate("store.checkout.substituteAsk") },
            { value: 2, label: translate("store.checkout.substituteLimit") },
          ]}
        />
        {substitutionPreference === 2 && (
          <label className="field substitution-price">
            <span className="field__label">{translate("store.checkout.maxUnitPrice")}</span>
            <input
              className="input"
              type="number"
              inputMode="decimal"
              min={item.unitPrice}
              step="0.01"
              value={maximumUnitPrice}
              onChange={(event) => onMaximumUnitPriceChange?.(event.target.value)}
            />
          </label>
        )}
        {substitutionPreference > 0 && <small className="muted">{translate("store.checkout.substituteNote")}</small>}
      </fieldset>
    </div>
  );
}
