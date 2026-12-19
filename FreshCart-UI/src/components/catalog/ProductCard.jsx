import { useState } from "react";
import { Icon } from "../Icon";
import { QuantityStepper } from "../QuantityStepper";
import { ProductImage } from "./ProductImage";
import { money } from "../../utils/format";
import { translate } from "../../translations/index.js";

const lowStockLimit = 5;

/**
 * Product tile: image with badges, name, pack, price, quantity stepper and the add / buy actions.
 * onAdd(product, quantity) and onBuyNow(quantity) receive the quantity chosen on the card.
 * Discount and low stock badges appear only when the product carries compareAtPrice / discountPercent
 * or lowStock / availableQuantity.
 */
export function ProductCard({ product, onAdd, isAdding = false, onView, onBuyNow, showQuantity = true }) {
  const [quantity, setQuantity] = useState(1);
  const unavailable = product.isAvailable === false;
  const price = product.price ?? product.unitPrice;
  const discount = product.discountPercent ||
    (product.compareAtPrice > price ? Math.round((1 - price / product.compareAtPrice) * 100) : 0);
  const lowStock = !unavailable && (product.lowStock ||
    (product.availableQuantity > 0 && product.availableQuantity <= lowStockLimit));

  return (
    <article className={"product-card" + (unavailable ? " product-card--unavailable" : "")}>
      <div className="product-card__media">
        <button
          type="button"
          className="media-link product-card__image"
          onClick={onView}
          aria-label={translate("catalog.viewProduct", { name: product.name })}
        >
          <ProductImage src={product.imageUrl} name={product.name} />
        </button>
        <div className="product-card__badges">
          {discount > 0 && <span className="badge badge--sale">{translate("store.badge.off", { percent: discount })}</span>}
          {lowStock && <span className="badge badge--warning">{translate("store.badge.lowStock")}</span>}
          {unavailable && <span className="badge badge--muted">{translate("catalog.unavailable")}</span>}
        </div>
      </div>
      <div className="product-card__content">
        {product.shopName && <p className="product-card__shop"><Icon name="store" size={14} /> {product.shopName}</p>}
        <h3>
          <button type="button" className="product-name-link" onClick={onView}>
            {product.name}
          </button>
        </h3>
        <div className="product-card__meta">
          <span>{product.unitQuantity} {product.unitName}</span>
          {product.taxConfigured && <span>{translate("catalog.gst", { rate: product.gstRate })}</span>}
        </div>
        <div className="product-card__price">
          <div>
            <strong>{money(price, product.currencyCode)}</strong>
            {discount > 0 && product.compareAtPrice > 0 && (
              <s>{money(product.compareAtPrice, product.currencyCode)}</s>
            )}
          </div>
          {!unavailable && showQuantity && (
            <QuantityStepper
              size="sm"
              name={product.name}
              value={quantity}
              onChange={setQuantity}
              disabled={isAdding}
            />
          )}
        </div>
        <div className="product-card__buttons">
          <button
            type="button"
            className="button button--primary"
            disabled={isAdding || unavailable}
            onClick={() => onAdd?.(product, quantity)}
          >
            {!isAdding && <Icon name="cart" size={16} />}
            {translate(isAdding ? "catalog.adding" : "catalog.add")}
          </button>
          {onBuyNow && (
            <button
              type="button"
              className="button button--secondary"
              disabled={isAdding || unavailable}
              onClick={() => onBuyNow(quantity)}
            >
              {translate("catalog.buy")}
            </button>
          )}
        </div>
      </div>
    </article>
  );
}
