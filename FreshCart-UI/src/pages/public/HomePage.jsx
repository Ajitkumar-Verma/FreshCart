import { useState } from "react";
import { apiRoutes } from "../../config/api";
import { useResource } from "../../hooks/useResource";
import { customerApi } from "../../api/customerApi";
import { CategoryIcon } from "../../components/catalog/CategoryIcon";
import { ProductGrid } from "../../components/catalog/ProductGrid";
import { Button } from "../../components/Button";
import { EmptyState } from "../../components/EmptyState";
import { Icon } from "../../components/Icon";
import { Skeleton } from "../../components/Skeleton";
import { routes } from "../../config/routes";
import { translate } from "../../translations/index.js";
import { toast } from "../../utils/toast";

const perks = [
  ["leaf", "fresh"],
  ["truck", "delivery"],
  ["store", "local"],
  ["shield", "secure"],
];

export function HomePage({ onNavigate, onBuyNow }) {
  const categories = useResource(apiRoutes.categories, { errorPage: false });
  const picks = useResource(apiRoutes.productsPage + "?pageSize=8", { errorPage: false });
  const [term, setTerm] = useState("");
  const [addingId, setAddingId] = useState("");
  const items = categories.data || [];
  const products = picks.data?.items || [];

  const search = (event) => {
    event.preventDefault();
    const value = term.trim();
    onNavigate(value ? routes.productSearchPrefix + encodeURIComponent(value) : routes.products);
  };
  const addToCart = async (product, quantity = 1) => {
    setAddingId(product.productVariantId);
    try {
      await customerApi.addCartItem(product.productVariantId, { quantity });
      toast.success(translate("store.cart.added", { name: product.name }));
    } catch {
      /* The request layer reports the failure. */
    } finally {
      setAddingId("");
    }
  };

  return (
    <div className="storefront-home">
      <section className="storefront-hero" aria-labelledby="storefront-title">
        <div className="storefront-hero__content">
          <p className="storefront-hero__eyebrow">
            <span aria-hidden="true" /> {translate("home.eyebrow")}
          </p>
          <h1 id="storefront-title">{translate("home.title")}</h1>
          <p className="storefront-hero__description">{translate("home.description")}</p>
          <form className="hero-search" role="search" onSubmit={search}>
            <Icon name="search" size={20} />
            <label className="sr-only" htmlFor="hero-search">{translate("filter.search")}</label>
            <input
              id="hero-search"
              className="hero-search__input"
              type="search"
              inputMode="search"
              enterKeyHint="search"
              value={term}
              placeholder={translate("filter.placeholder")}
              onChange={(event) => setTerm(event.target.value)}
            />
            <Button type="submit" size="small">{translate("store.home.search")}</Button>
          </form>
          <div className="storefront-hero__actions">
            <Button size="large" onClick={() => onNavigate(routes.products)}>
              {translate("home.browse")} <Icon name="arrow" size={19} />
            </Button>
            <Button size="large" variant="secondary" onClick={() => onNavigate(routes.shops)}>
              {translate("home.shops")}
            </Button>
          </div>
        </div>
        <div className="storefront-hero__media">
          <img
            src="/freshcart-harvest-v1.jpg"
            alt={translate("home.imageAlt")}
            width="1536"
            height="1024"
            fetchPriority="high"
          />
          <span className="hero-badge"><Icon name="leaf" size={18} /> {translate("store.home.badge")}</span>
        </div>
      </section>

      <section className="storefront-perks" aria-label={translate("store.home.perks")}>
        {perks.map(([icon, key]) => (
          <div className="perk" key={key}>
            <span className="perk__icon" aria-hidden="true"><Icon name={icon} size={20} /></span>
            <div>
              <strong>{translate("store.perk." + key)}</strong>
              <small>{translate("store.perk." + key + "Hint")}</small>
            </div>
          </div>
        ))}
      </section>

      <section className="storefront-categories" aria-labelledby="category-title">
        <div className="storefront-section-heading">
          <div>
            <p className="storefront-kicker">{translate("home.categoryKicker")}</p>
            <h2 id="category-title">{translate("home.categoryTitle")}</h2>
          </div>
          <button type="button" className="storefront-link" onClick={() => onNavigate(routes.products)}>
            {translate("home.allProducts")} <Icon name="arrow" size={18} />
          </button>
        </div>
        {categories.loading && !items.length && (
          <div className="storefront-category-grid" aria-busy="true">
            {Array.from({ length: 6 }, (_, index) => (
              <Skeleton key={index} height={96} radius="var(--radius-lg)" />
            ))}
          </div>
        )}
        {items.length > 0 && (
          <div className="storefront-category-grid">
            {items.map((category) => (
              <button
                type="button"
                key={category.id}
                className="storefront-category"
                onClick={() => onNavigate(routes.categoryPagePrefix + category.id)}
              >
                <CategoryIcon name={category.name} />
                <span className="storefront-category__name">{category.name}</span>
                <Icon name="chevronRight" size={18} />
              </button>
            ))}
          </div>
        )}
        {!categories.loading && !items.length && (
          <EmptyState icon="grid" hint={categories.error ? translate("home.loadError") : translate("home.noCategories")}>
            {categories.error && (
              <Button variant="secondary" onClick={categories.refresh}>{translate("home.refresh")}</Button>
            )}
          </EmptyState>
        )}
      </section>

      {(picks.loading || products.length > 0) && (
        <section className="storefront-categories" aria-labelledby="picks-title">
          <div className="storefront-section-heading">
            <div>
              <p className="storefront-kicker">{translate("store.home.picksKicker")}</p>
              <h2 id="picks-title">{translate("store.home.picksTitle")}</h2>
            </div>
            <button type="button" className="storefront-link" onClick={() => onNavigate(routes.products)}>
              {translate("home.allProducts")} <Icon name="arrow" size={18} />
            </button>
          </div>
          <ProductGrid
            items={products}
            loading={picks.loading}
            addingId={addingId}
            onAdd={addToCart}
            onBuyNow={onBuyNow}
            onNavigate={onNavigate}
            skeletons={4}
          />
        </section>
      )}

      <section className="storefront-guide" aria-labelledby="guide-title">
        <div>
          <p className="storefront-kicker">{translate("home.guideKicker")}</p>
          <h2 id="guide-title">{translate("home.guideTitle")}</h2>
        </div>
        <div className="storefront-guide__steps">
          {["browse", "compare", "checkout"].map((step, index) => (
            <article key={step}>
              <span className="storefront-guide__number">0{index + 1}</span>
              <h3>{translate("home." + step + "Title")}</h3>
              <p>{translate("home." + step + "Description")}</p>
            </article>
          ))}
        </div>
      </section>
    </div>
  );
}
