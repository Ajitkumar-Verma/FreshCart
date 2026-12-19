import { Skeleton } from "../Skeleton";
import { ProductCard } from "./ProductCard";
import { routes } from "../../config/routes";

export function ProductCardSkeleton() {
  return (
    <div className="product-card product-card--skeleton" aria-hidden="true">
      <Skeleton height="auto" radius="0" className="product-card__skeleton-media" />
      <div className="product-card__content">
        <Skeleton width="40%" height={12} />
        <Skeleton width="85%" height={18} />
        <Skeleton width="55%" height={12} />
        <Skeleton width="100%" height={44} radius="var(--radius-md)" />
      </div>
    </div>
  );
}

/** Responsive grid of ProductCards; while loading the first page it shows skeleton cards. */
export function ProductGrid({ items = [], loading = false, addingId = "", onAdd, onBuyNow, onNavigate, skeletons = 8 }) {
  if (loading && !items.length) {
    return (
      <div className="product-grid" aria-busy="true">
        {Array.from({ length: skeletons }, (_, index) => <ProductCardSkeleton key={index} />)}
      </div>
    );
  }
  return (
    <div className="product-grid" aria-busy={loading}>
      {items.map((product) => (
        <ProductCard
          key={product.productVariantId || product.id}
          product={product}
          onAdd={onAdd}
          onBuyNow={onBuyNow ? (quantity) => onBuyNow(product.productVariantId, quantity) : undefined}
          onView={() => onNavigate(routes.productPagePrefix + product.productId)}
          isAdding={addingId === product.productVariantId}
        />
      ))}
    </div>
  );
}
