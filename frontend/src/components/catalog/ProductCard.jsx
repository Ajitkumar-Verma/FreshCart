import { Card } from "../ui/Card";
import { Icon } from "../ui/Icon";
import { ProductImage } from "./ProductImage";
import { money } from "../../utils/format";
import { translate } from "../../translations";

export function ProductCard({ product, onAdd, isAdding = false, onView, onBuyNow }) {
  return (
    <Card className="product-card">
      <button
        className="media-link product-card__image"
        onClick={onView}
        aria-label={translate("catalog.viewProduct", { name: product.name })}
      >
        <ProductImage src={product.imageUrl} name={product.name} />
      </button>
      <div className="product-card__content">
        <h3>
          <button className="product-name-link" onClick={onView}>
            {product.name}
          </button>
        </h3>
        <div className="product-card__meta">
          <span>{product.unitQuantity} {product.unitName}</span>
          {product.taxConfigured && (
            <span>{translate("catalog.gst", { rate: product.gstRate })}</span>
          )}
        </div>
        <div className="product-card__price">
          <strong>{money(product.price ?? product.unitPrice, product.currencyCode)}</strong>
          <span className={product.isAvailable === false ? "danger-text" : "stock-available"}>
            {translate(product.isAvailable === false ? "catalog.unavailable" : "catalog.available")}
          </span>
        </div>
        <div className="product-card__buttons">
          <button
            className="button button--purchase"
            disabled={isAdding || product.isAvailable === false}
            onClick={() => onAdd?.(product)}
          >
            {!isAdding && <Icon name="plus" size={16} />}
            {translate(isAdding ? "catalog.adding" : "catalog.add")}
          </button>
          {onBuyNow && (
            <button
              className="button button--secondary"
              disabled={isAdding || product.isAvailable === false}
              onClick={onBuyNow}
            >
              {translate("catalog.buy")}
            </button>
          )}
        </div>
      </div>
    </Card>
  );
}
